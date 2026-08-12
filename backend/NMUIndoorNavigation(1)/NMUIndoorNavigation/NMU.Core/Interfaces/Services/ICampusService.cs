using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Campus;

namespace NMU.Core.Interfaces.Services;


public interface ICampusService
{
    Task<IEnumerable<CampusDto>> GetAllAsync();

    Task<CampusDto?> GetByIdAsync(int id);

    Task<CampusDto> CreateAsync(CreateCampusDto dto);

    Task<bool> UpdateAsync(int id, UpdateCampusDto dto);

    Task<bool> DeleteAsync(int id);
}
