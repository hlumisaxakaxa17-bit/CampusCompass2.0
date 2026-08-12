using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Navigation;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NavigationController : ControllerBase
{
    private readonly INavigationService _navigationService;

    public NavigationController(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [HttpPost("route")]
    public async Task<ActionResult<RouteResponseDto>> GetRoute(RouteRequestDto request)
    {
        var route = await _navigationService.FindShortestPathAsync(request);

        return Ok(route);
    }
}
