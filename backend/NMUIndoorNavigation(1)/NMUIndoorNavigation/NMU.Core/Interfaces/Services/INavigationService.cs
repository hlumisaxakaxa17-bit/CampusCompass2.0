using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Navigation;

namespace NMU.Core.Interfaces.Services;

public interface INavigationService
{
    Task<RouteResponseDto> FindShortestPathAsync(RouteRequestDto request);
}