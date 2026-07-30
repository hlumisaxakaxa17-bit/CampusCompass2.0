using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface IFloorRepository
{
    Task<IEnumerable<Floor>> GetAllAsync();

    Task<IEnumerable<Floor>> GetByBuildingAsync(int buildingId);

    Task<Floor?> GetByIdAsync(int id);

    Task<Floor> AddAsync(Floor floor);

    Task UpdateAsync(Floor floor);

    Task DeleteAsync(int id);
}
