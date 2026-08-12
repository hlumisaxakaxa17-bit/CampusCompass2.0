using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Infrastructure.Data;

namespace NMU.Infrastructure.Repositories;

public class BuildingRepository : IBuildingRepository
{
    private readonly ApplicationDbContext _context;

    public BuildingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Building>> GetAllAsync()
    {
        return await _context.Buildings
            .Include(b => b.Campus)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Building>> GetByCampusAsync(int campusId)
    {
        return await _context.Buildings
            .Where(b => b.CampusId == campusId)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<Building?> GetByIdAsync(int id)
    {
        return await _context.Buildings
            .Include(b => b.Campus)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Building> AddAsync(Building building)
    {
        _context.Buildings.Add(building);
        await _context.SaveChangesAsync();

        return building;
    }

    public async Task UpdateAsync(Building building)
    {
        _context.Buildings.Update(building);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var building = await _context.Buildings.FindAsync(id);

        if (building == null)
            return;

        _context.Buildings.Remove(building);
        await _context.SaveChangesAsync();
    }
}
