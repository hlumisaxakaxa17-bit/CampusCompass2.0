using System;
using System.Collections.Generic;
using System.Text;
namespace NMU.Core.DTOs.Navigation;

public class RouteRequestDto
{
    public int StartNodeId { get; set; }

    public int EndNodeId { get; set; }
}
