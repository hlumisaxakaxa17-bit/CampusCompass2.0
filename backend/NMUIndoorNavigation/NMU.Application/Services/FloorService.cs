using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Floor;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;

namespace NMU.Application.Services;

public class FloorService : IFloorService
{
    private readonly IFloorRepository _repository;

    public FloorService(IFloorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<FloorDto>> GetAllAsync()
    {
        var floors = await _repository.GetAllAsync();

        return floors.Select(f => new FloorDto
        {
            Id = f.Id,
            Number = f.Number,
            BuildingId = f.BuildingId,
            BuildingName = f.Building?.Name ?? string.Empty
        });
    }

    public async Task<IEnumerable<FloorDto>> GetByBuildingAsync(int buildingId)
    {
        var floors = await _repository.GetByBuildingAsync(buildingId);

        return floors.Select(f => new FloorDto
        {
            Id = f.Id,
            Number = f.Number,
            BuildingId = f.BuildingId,
            BuildingName = f.Building?.Name ?? string.Empty
        });
    }

    public async Task<FloorDto?> GetByIdAsync(int id)
    {
        var floor = await _repository.GetByIdAsync(id);

        if (floor == null)
            return null;

        return new FloorDto
        {
            Id = floor.Id,
            Number = floor.Number,
            BuildingId = floor.BuildingId,
            BuildingName = floor.Building?.Name ?? string.Empty
        };
    }

    public async Task<FloorDto> CreateAsync(CreateFloorDto dto)
    {
        var floor = new Floor
        {
            Number = dto.Number,
            BuildingId = dto.BuildingId
        };

        floor = await _repository.AddAsync(floor);

        return new FloorDto
        {
            Id = floor.Id,
            Number = floor.Number,
            BuildingId = floor.BuildingId
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateFloorDto dto)
    {
        var floor = await _repository.GetByIdAsync(id);

        if (floor == null)
            return false;

        floor.Number = dto.Number;
        floor.BuildingId = dto.BuildingId;

        await _repository.UpdateAsync(floor);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var floor = await _repository.GetByIdAsync(id);

        if (floor == null)
            return false;

        await _repository.DeleteAsync(id);

        return true;
    }
}
