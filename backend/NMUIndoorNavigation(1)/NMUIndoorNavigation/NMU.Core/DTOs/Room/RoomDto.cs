using System;
using System.Collections.Generic;
using System.Text;
namespace NMU.Core.DTOs.Room;

public class RoomDto
{
    public int Id { get; set; }

    public string RoomNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int FloorId { get; set; }

    public int FloorNumber { get; set; }
}
