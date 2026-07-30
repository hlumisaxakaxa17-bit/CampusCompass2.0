using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Building;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;

namespace NMU.Application.Services;

public class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _repository;

    public BuildingService(IBuildingRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BuildingDto>> GetAllAsync()
    {
        var buildings = await _repository.GetAllAsync();

        return buildings.Select(b => new BuildingDto
        {
            Id = b.Id,
            Name = b.Name,
            CampusId = b.CampusId,
            CampusName = b.Campus?.Name ?? string.Empty
        });
    }

    public async Task<IEnumerable<BuildingDto>> GetByCampusAsync(int campusId)
    {
        var buildings = await _repository.GetByCampusAsync(campusId);

        return buildings.Select(b => new BuildingDto
        {
            Id = b.Id,
            Name = b.Name,
            CampusId = b.CampusId,
            CampusName = b.Campus?.Name ?? string.Empty
        });
    }

    public async Task<BuildingDto?> GetByIdAsync(int id)
    {
        var building = await _repository.GetByIdAsync(id);

        if (building == null)
            return null;

        return new BuildingDto
        {
            Id = building.Id,
            Name = building.Name,
            CampusId = building.CampusId,
            CampusName = building.Campus?.Name ?? string.Empty
        };
    }

    public async Task<BuildingDto> CreateAsync(CreateBuildingDto dto)
    {
        var building = new Building
        {
            Name = dto.Name,
            CampusId = dto.CampusId
        };

        building = await _repository.AddAsync(building);

        return new BuildingDto
        {
            Id = building.Id,
            Name = building.Name,
            CampusId = building.CampusId
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateBuildingDto dto)
    {
        var building = await _repository.GetByIdAsync(id);

        if (building == null)
            return false;

        building.Name = dto.Name;
        building.CampusId = dto.CampusId;

        await _repository.UpdateAsync(building);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var building = await _repository.GetByIdAsync(id);

        if (building == null)
            return false;

        await _repository.DeleteAsync(id);

        return true;
    }
}
