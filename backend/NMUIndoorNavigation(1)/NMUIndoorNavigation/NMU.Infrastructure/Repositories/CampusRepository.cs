using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Infrastructure.Data;

namespace NMU.Infrastructure.Repositories;

public class CampusRepository : ICampusRepository
{
    private readonly ApplicationDbContext _context;

    public CampusRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Campus>> GetAllAsync()
    {
        return await _context.Campuses
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Campus?> GetByIdAsync(int id)
    {
        return await _context.Campuses.FindAsync(id);
    }

    public async Task<Campus> AddAsync(Campus campus)
    {
        _context.Campuses.Add(campus);
        await _context.SaveChangesAsync();
        return campus;
    }

    public async Task UpdateAsync(Campus campus)
    {
        _context.Campuses.Update(campus);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var campus = await _context.Campuses.FindAsync(id);

        if (campus == null)
            return;

        _context.Campuses.Remove(campus);
        await _context.SaveChangesAsync();
    }
}
