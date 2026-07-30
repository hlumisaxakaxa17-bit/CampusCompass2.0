using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface ICampusRepository
{
    Task<IEnumerable<Campus>> GetAllAsync();

    Task<Campus?> GetByIdAsync(int id);

    Task<Campus> AddAsync(Campus campus);

    Task UpdateAsync(Campus campus);

    Task DeleteAsync(int id);
}
