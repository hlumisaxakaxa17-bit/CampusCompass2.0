using System;
using System.Collections.Generic;
using System.Text;
namespace NMU.Core.Entities;

public class NavigationEdge : BaseEntity
{
    public int FromNodeId { get; set; }

    public NavigationNode FromNode { get; set; } = null!;

    public int ToNodeId { get; set; }

    public NavigationNode ToNode { get; set; } = null!;

    // Distance in metres
    public double Distance { get; set; }
}
