using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
namespace NMU.Core.DTOs.Navigation;

public class RouteResponseDto
{
    public List<String> Route { get; set; } = new();

    public double TotalDistance { get; set; }
}
