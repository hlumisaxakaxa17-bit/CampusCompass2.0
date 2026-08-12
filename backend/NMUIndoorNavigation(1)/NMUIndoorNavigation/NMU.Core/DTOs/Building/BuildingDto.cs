using System;
using System.Collections.Generic;
using System.Text;

namespace NMU.Core.DTOs.Building;

public class BuildingDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CampusId { get; set; }

    public string CampusName { get; set; } = string.Empty;
}
