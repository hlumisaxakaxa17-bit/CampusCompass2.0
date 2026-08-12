using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Infrastructure.Data;

namespace NMU.Infrastructure.Repositories;

public class FloorRepository : IFloorRepository
{
    private readonly ApplicationDbContext _context;

    public FloorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Floor>> GetAllAsync()
    {
        return await _context.Floors
            .Include(f => f.Building)
            .OrderBy(f => f.Number)
            .ToListAsync();
    }

    public async Task<IEnumerable<Floor>> GetByBuildingAsync(int buildingId)
    {
        return await _context.Floors
            .Where(f => f.BuildingId == buildingId)
            .OrderBy(f => f.Number)
            .ToListAsync();
    }

    public async Task<Floor?> GetByIdAsync(int id)
    {
        return await _context.Floors
            .Include(f => f.Building)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<Floor> AddAsync(Floor floor)
    {
        _context.Floors.Add(floor);
        await _context.SaveChangesAsync();
        return floor;
    }

    public async Task UpdateAsync(Floor floor)
    {
        _context.Floors.Update(floor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var floor = await _context.Floors.FindAsync(id);

        if (floor == null)
            return;

        _context.Floors.Remove(floor);
        await _context.SaveChangesAsync();
    }
}
