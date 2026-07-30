using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Navigation;
using NMU.Core.Interfaces.Services;
[ApiController]
[Route("api/[controller]")]
public class NavigationController : ControllerBase
{
    private readonly INavigationService _service;

    public NavigationController(INavigationService service)
    {
        _service = service;
    }

    [HttpPost("route")]
    public async Task<IActionResult> GetRoute(RouteRequestDto request)
    {
        var route = await _service.FindShortestPathAsync(request);

        return Ok(route);
    }
    [HttpPost("navigate")]
    public async Task<IActionResult> Navigate(NavigateRequestDto request)
    {
        var route = await _service.NavigateFromQRCodeAsync(request);

        if (!route.Route.Any())
            return NotFound("No route could be found.");

        return Ok(route);
    }
    [HttpGet("destinations")]
    public async Task<IActionResult> GetDestinations()
    {
        var destinations = await _service.GetDestinationsAsync();

        return Ok(destinations);
    }

}
