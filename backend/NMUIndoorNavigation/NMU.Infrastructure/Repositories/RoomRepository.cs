using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Infrastructure.Data;

namespace NMU.Infrastructure.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _context;

    public RoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Room>> GetAllAsync()
    {
        return await _context.Rooms
            .Include(r => r.Floor)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<Room>> GetByFloorAsync(int floorId)
    {
        return await _context.Rooms
            .Where(r => r.FloorId == floorId)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _context.Rooms
            .Include(r => r.Floor)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
    public async Task<IEnumerable<Room>> SearchAsync(string query)
    {
        query = query.Trim().ToLower();

        return await _context.Rooms
            .Include(r => r.Floor)
            .Where(r =>
                r.RoomNumber.ToLower().Contains(query) ||
                (r.Description != null &&
                 r.Description.ToLower().Contains(query)))
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<Room> AddAsync(Room room)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return room;
    }

    public async Task UpdateAsync(Room room)
    {
        _context.Rooms.Update(room);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
            return;

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
    }
}
