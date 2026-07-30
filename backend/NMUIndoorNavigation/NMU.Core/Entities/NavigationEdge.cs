using System.ComponentModel.DataAnnotations;

namespace NMU.Core.Entities;

public class NavigationEdge : BaseEntity
{
    public int FromNodeId { get; set; }

    public NavigationNode FromNode { get; set; } = null!;

    public int ToNodeId { get; set; }

    public NavigationNode ToNode { get; set; } = null!;

    /// <summary>
    /// Distance in metres
    /// </summary>
    public double Distance { get; set; }

    /// <summary>
    /// Can travel in both directions
    /// </summary>
    public bool IsBidirectional { get; set; } = true;

    /// <summary>
    /// Wheelchair friendly
    /// </summary>
    public bool IsAccessible { get; set; } = true;

    /// <summary>
    /// Uses stairs
    /// </summary>
    public bool IsStair { get; set; }

    /// <summary>
    /// Uses elevator
    /// </summary>
    public bool IsElevator { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }
}
