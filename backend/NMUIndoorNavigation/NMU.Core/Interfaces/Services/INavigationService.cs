using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Navigation;

namespace NMU.Core.Interfaces.Services;

public interface INavigationService
{
    Task<RouteResponseDto> FindShortestPathAsync(RouteRequestDto request);
    Task<RouteResponseDto> NavigateFromQRCodeAsync(NavigateRequestDto request);
    Task<List<DestinationDto>> GetDestinationsAsync();
    Task<List<DestinationDto>> SearchDestinationsAsync(string search);
}