using NMU.Core.DTOs.Campus;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace NMU.Application.Services;

public class CampusService : ICampusService
{
    private readonly ICampusRepository _repository;

    public CampusService(ICampusRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CampusDto>> GetAllAsync()
    {
        var campuses = await _repository.GetAllAsync();

        return campuses.Select(c => new CampusDto
        {
            Id = c.Id,
            Name = c.Name
        });
    }

    public async Task<CampusDto?> GetByIdAsync(int id)
    {
        var campus = await _repository.GetByIdAsync(id);

        if (campus == null)
            return null;

        return new CampusDto
        {
            Id = campus.Id,
            Name = campus.Name
        };
    }

    public async Task<CampusDto> CreateAsync(CreateCampusDto dto)
    {
        var campus = new Campus
        {
            Name = dto.Name
        };

        await _repository.AddAsync(campus);

        return new CampusDto
        {
            Id = campus.Id,
            Name = campus.Name
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateCampusDto dto)
    {
        var campus = await _repository.GetByIdAsync(id);

        if (campus == null)
            return false;

        campus.Name = dto.Name;

        await _repository.UpdateAsync(campus);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var campus = await _repository.GetByIdAsync(id);

        if (campus == null)
            return false;

        await _repository.DeleteAsync(id);

        return true;
    }
}
