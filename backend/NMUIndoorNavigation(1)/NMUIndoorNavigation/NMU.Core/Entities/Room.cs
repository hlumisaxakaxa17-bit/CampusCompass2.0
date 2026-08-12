using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.Entities;

public class Room : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string RoomNumber { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public int FloorId { get; set; }

    public Floor Floor { get; set; } = null!;
}
