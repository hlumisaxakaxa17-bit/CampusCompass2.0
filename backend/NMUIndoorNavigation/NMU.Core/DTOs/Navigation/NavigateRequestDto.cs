using System;
using System.Collections.Generic;
using System.Text;
namespace NMU.Core.DTOs.Navigation;

public class NavigateRequestDto
{
    public string QRCode { get; set; } = string.Empty;

    public int DestinationNodeId { get; set; }
}
