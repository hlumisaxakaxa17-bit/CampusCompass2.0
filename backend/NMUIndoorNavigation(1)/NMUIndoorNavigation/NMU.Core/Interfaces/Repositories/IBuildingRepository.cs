using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface IBuildingRepository
{
    Task<IEnumerable<Building>> GetAllAsync();

    Task<IEnumerable<Building>> GetByCampusAsync(int campusId);

    Task<Building?> GetByIdAsync(int id);

    Task<Building> AddAsync(Building building);

    Task UpdateAsync(Building building);

    Task DeleteAsync(int id);
}
