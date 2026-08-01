using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface IRoomRepository
{
    Task<IEnumerable<Room>> GetAllAsync();

    Task<IEnumerable<Room>> GetByFloorAsync(int floorId);

    Task<Room?> GetByIdAsync(int id);

    Task<IEnumerable<Room>> SearchAsync(string query);

    Task<Room> AddAsync(Room room);

    Task UpdateAsync(Room room);

    Task DeleteAsync(int id);
}
