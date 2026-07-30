using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
namespace NMU.Core.DTOs.Navigation;

public class RouteResponseDto
{

    public string CurrentLocation { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;

    public List<string> Route { get; set; } = new();

    public List<string> Instructions { get; set; } = new();

    public double TotalDistance { get; set; }
}
