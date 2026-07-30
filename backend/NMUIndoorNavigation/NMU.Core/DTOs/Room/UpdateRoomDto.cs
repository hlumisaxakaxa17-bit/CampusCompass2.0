using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.DTOs.Room;

public class UpdateRoomDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public string RoomNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public int FloorId { get; set; }
}
