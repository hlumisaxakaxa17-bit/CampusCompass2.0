using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface INavigationRepository
{
    Task<List<NavigationNode>> GetNodesAsync();

    Task<List<NavigationEdge>> GetEdgesAsync();
    Task<List<NavigationNode>> SearchNodesAsync(string search);
}
