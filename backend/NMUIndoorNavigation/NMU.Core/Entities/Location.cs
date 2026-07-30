using NMU.Core.Enums;
using System.ComponentModel.DataAnnotations;



namespace NMU.Core.Entities;

public class Location : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Code { get; set; }

    public LocationType Type { get; set; }

    public int BuildingId { get; set; }

    public Building Building { get; set; } = null!;

    public int FloorId { get; set; }

    public Floor Floor { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsPublic { get; set; } = true;

    public ICollection<NavigationNode> NavigationNodes { get; set; }
        = new List<NavigationNode>();
}
