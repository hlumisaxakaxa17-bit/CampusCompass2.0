using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Infrastructure.Data;

namespace NMU.Infrastructure.Repositories;

public class NavigationRepository : INavigationRepository
{
    private readonly ApplicationDbContext _context;

    public NavigationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<NavigationNode>> GetNodesAsync()
    {
        return await _context.NavigationNodes
            .Include(n => n.Room)
            .ToListAsync();
    }

    public async Task<List<NavigationEdge>> GetEdgesAsync()
    {
        return await _context.NavigationEdges
            .ToListAsync();
    }
    public async Task<List<NavigationNode>> SearchNodesAsync(string search)
    {
        search = search.Trim().ToLower();

        return await _context.NavigationNodes
            .Include(n => n.Room)
            .Where(n =>
                n.Name.ToLower().Contains(search) ||
                (n.Room != null &&
                 n.Room.RoomNumber.ToLower().Contains(search)))
            .OrderBy(n => n.Name)
            .ToListAsync();
    }
}
