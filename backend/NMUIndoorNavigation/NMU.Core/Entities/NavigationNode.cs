using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.Entities;

public class NavigationNode : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Corridor, Room, Stair, Lift, Entrance...
    [Required]
    public string Type { get; set; } = string.Empty;

    public int BuildingId { get; set; }

    public Building Building { get; set; } = null!;

    public int FloorId { get; set; }

    public Floor Floor { get; set; } = null!;

    // Optional link to a room
    public int? RoomId { get; set; }

    public Room? Room { get; set; }

    public ICollection<NavigationEdge> SourceEdges { get; set; } = new List<NavigationEdge>();

    public ICollection<NavigationEdge> DestinationEdges { get; set; } = new List<NavigationEdge>();
    public ICollection<QRCode> QRCodes { get; set; } = new List <QRCode>();
}
