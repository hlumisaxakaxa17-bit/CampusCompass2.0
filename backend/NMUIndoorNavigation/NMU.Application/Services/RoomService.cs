using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.DTOs.Room;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Core.Interfaces.Services;

namespace NMU.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _repository;

    public RoomService(IRoomRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RoomDto>> GetAllAsync()
    {
        var rooms = await _repository.GetAllAsync();

        return rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            RoomNumber = r.RoomNumber,
            Description = r.Description ?? string.Empty,
            FloorId = r.FloorId,
            FloorNumber = r.Floor?.Number ?? 0
        });
    }

    public async Task<IEnumerable<RoomDto>> GetByFloorAsync(int floorId)
    {
        var rooms = await _repository.GetByFloorAsync(floorId);

        return rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            RoomNumber = r.RoomNumber,
            Description = r.Description ?? string.Empty,
            FloorId = r.FloorId,
            FloorNumber = r.Floor?.Number ?? 0
        });
    }

    public async Task<RoomDto?> GetByIdAsync(int id)
    {
        var room = await _repository.GetByIdAsync(id);

        if (room == null)
            return null;

        return new RoomDto
        {
            Id = room.Id,
            RoomNumber = room.RoomNumber,
            Description = room.Description ?? string.Empty,
            FloorId = room.FloorId,
            FloorNumber = room.Floor?.Number ?? 0
        };
    }
    public async Task<IEnumerable<RoomDto>> SearchAsync(string query)
    {
        var rooms = await _repository.SearchAsync(query);

        return rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            RoomNumber = r.RoomNumber,
            Description = r.Description ?? string.Empty,
            FloorId = r.FloorId,
            FloorNumber = r.Floor?.Number ?? 0
        });
    }

    public async Task<RoomDto> CreateAsync(CreateRoomDto dto)
    {
        var room = new Room
        {
            RoomNumber = dto.RoomNumber,
            Description = dto.Description,
            FloorId = dto.FloorId
        };

        room = await _repository.AddAsync(room);

        return new RoomDto
        {
            Id = room.Id,
            RoomNumber = room.RoomNumber,
            Description = room.Description ?? string.Empty,
            FloorId = room.FloorId
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateRoomDto dto)
    {
        var room = await _repository.GetByIdAsync(id);

        if (room == null)
            return false;

        room.RoomNumber = dto.RoomNumber;
        room.Description = dto.Description;
        room.FloorId = dto.FloorId;

        await _repository.UpdateAsync(room);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var room = await _repository.GetByIdAsync(id);

        if (room == null)
            return false;

        await _repository.DeleteAsync(id);

        return true;
    }
}
