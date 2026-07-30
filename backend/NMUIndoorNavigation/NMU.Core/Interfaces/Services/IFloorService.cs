using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Floor;

namespace NMU.Core.Interfaces.Services;

public interface IFloorService
{
    Task<IEnumerable<FloorDto>> GetAllAsync();

    Task<IEnumerable<FloorDto>> GetByBuildingAsync(int buildingId);

    Task<FloorDto?> GetByIdAsync(int id);

    Task<FloorDto> CreateAsync(CreateFloorDto dto);

    Task<bool> UpdateAsync(int id, UpdateFloorDto dto);

    Task<bool> DeleteAsync(int id);
}
