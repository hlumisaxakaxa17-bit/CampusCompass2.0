using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.Entities;

public class Floor : BaseEntity
{
    [Required]
    public int Number { get; set; }

    [Required]
    public int BuildingId { get; set; }

    public Building Building { get; set; } = null!;

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
