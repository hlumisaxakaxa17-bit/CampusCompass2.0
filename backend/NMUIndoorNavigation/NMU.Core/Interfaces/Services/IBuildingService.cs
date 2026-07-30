using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Building;

namespace NMU.Core.Interfaces.Services;

public interface IBuildingService
{
    Task<IEnumerable<BuildingDto>> GetAllAsync();

    Task<IEnumerable<BuildingDto>> GetByCampusAsync(int campusId);

    Task<BuildingDto?> GetByIdAsync(int id);

    Task<BuildingDto> CreateAsync(CreateBuildingDto dto);

    Task<bool> UpdateAsync(int id, UpdateBuildingDto dto);

    Task<bool> DeleteAsync(int id);
}
