using System.ComponentModel.DataAnnotations;

namespace NMU.Core.Entities;

public class NavigationNode : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Corridor, Room, Stair, Lift, Entrance...
    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;

    public int BuildingId { get; set; }

    public Building Building { get; set; } = null!;

    public int FloorId { get; set; }

    public Floor Floor { get; set; } = null!;

    // Room relationship (Restored)
    public int? RoomId { get; set; }

    public Room? Room { get; set; }

    // Navigation coordinates
    public double X { get; set; }

    public double Y { get; set; }

    public bool IsAccessible { get; set; } = true;

    public bool IsEmergencyExit { get; set; }

    public string? Description { get; set; }

    public ICollection<NavigationEdge> SourceEdges { get; set; }
        = new List<NavigationEdge>();

    public ICollection<NavigationEdge> DestinationEdges { get; set; }
        = new List<NavigationEdge>();

    public ICollection<QRCode> QRCodes { get; set; }
        = new List<QRCode>();
}