using System;
using System.Collections.Generic;
using System.Text;
namespace NMU.Core.DTOs.Navigation;

public class RouteStepDto
{
    public int NodeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
}
