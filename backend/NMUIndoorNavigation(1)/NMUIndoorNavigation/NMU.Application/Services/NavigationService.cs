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

    public NavigationService(INavigationRepository repository)
    {
        _repository = repository;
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



        return response;

    }
}
