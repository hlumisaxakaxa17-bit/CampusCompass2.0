using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Navigation;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;

namespace NMU.Application.Services;

public class NavigationService : INavigationService
{
    private readonly INavigationRepository _repository;
    private readonly IQRCodeService _qrCodeService;

    public NavigationService(
     INavigationRepository repository,
     IQRCodeService qrCodeService)
    {
        _repository = repository;
        _qrCodeService = qrCodeService;
    }

    public async Task<RouteResponseDto> FindShortestPathAsync(RouteRequestDto request)

    {

        var nodes = (await _repository.GetNodesAsync()).ToList();

        var edges = (await _repository.GetEdgesAsync()).ToList();



        var distances = nodes.ToDictionary(n => n.Id, n => double.MaxValue);

        var previous = nodes.ToDictionary(n => n.Id, n => (int?)null);



        distances[request.StartNodeId] = 0;



        var unvisited = new HashSet<int>(nodes.Select(n => n.Id));



        while (unvisited.Count > 0)

        {

            var current = unvisited

                .OrderBy(id => distances[id])

                .First();



            unvisited.Remove(current);



            if (current == request.EndNodeId)

                break;



            foreach (var edge in edges.Where(e => e.FromNodeId == current))

            {

                var newDistance = distances[current] + edge.Distance;



                if (newDistance < distances[edge.ToNodeId])

                {

                    distances[edge.ToNodeId] = newDistance;

                    previous[edge.ToNodeId] = current;

                }

            }

        }



        var response = new RouteResponseDto();



        if (distances[request.EndNodeId] == double.MaxValue)

            return response;



        var currentNode = (int?)request.EndNodeId;



        while (currentNode != null)

        {

            var node = nodes.First(n => n.Id == currentNode.Value);



            response.Route.Insert(0, node.Name);



            currentNode = previous[currentNode.Value];

        }



        response.TotalDistance = distances[request.EndNodeId];

        for (int i = 0; i < response.Route.Count; i++)
        {
            if (i == 0)
            {
                response.Instructions.Add($"Start at {response.Route[i]}.");
            }
            else if (i == response.Route.Count - 1)
            {
                response.Instructions.Add($"Proceed to {response.Route[i]}. You have arrived.");
            }
            else
            {
                response.Instructions.Add($"Walk to {response.Route[i]}.");
            }
        }

        return response;

    }
    public async Task<RouteResponseDto> NavigateFromQRCodeAsync(NavigateRequestDto request)
    {
        var currentNode = await _qrCodeService.GetCurrentLocationAsync(request.QRCode);

        if (currentNode == null)
            return new RouteResponseDto();

        var route = await FindShortestPathAsync(new RouteRequestDto
        {
            StartNodeId = currentNode.Id,
            EndNodeId = request.DestinationNodeId
        });

        route.CurrentLocation = currentNode.Name;

        var destinationNode = (await _repository.GetNodesAsync())
            .FirstOrDefault(n => n.Id == request.DestinationNodeId);

        if (destinationNode != null)
        {
            route.Destination = destinationNode.Name;
        }

        return route;
    }
    public async Task<List<DestinationDto>> GetDestinationsAsync()
    {
        var nodes = await _repository.GetNodesAsync();

        return nodes
            .Select(n => new DestinationDto
            {
                Id = n.Id,
                Name = n.Name
            })
            .OrderBy(n => n.Name)
            .ToList();
    }
    public async Task<List<DestinationDto>> SearchDestinationsAsync(string search)
    {
        var nodes = await _repository.SearchNodesAsync(search);

        return nodes
            .Select(n => new DestinationDto
            {
                Id = n.Id,
                Name = n.Name
            })
            .OrderBy(n => n.Name)
            .ToList();
    }
}
