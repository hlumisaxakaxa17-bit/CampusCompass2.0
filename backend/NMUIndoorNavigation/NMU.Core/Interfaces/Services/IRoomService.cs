using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Room;

namespace NMU.Core.Interfaces.Services;

public interface IRoomService
{
    Task<IEnumerable<RoomDto>> GetAllAsync();

    Task<IEnumerable<RoomDto>> GetByFloorAsync(int floorId);

    Task<RoomDto?> GetByIdAsync(int id);

    Task<RoomDto> CreateAsync(CreateRoomDto dto);

    Task<bool> UpdateAsync(int id, UpdateRoomDto dto);

    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<RoomDto>> SearchAsync(string query);
}
