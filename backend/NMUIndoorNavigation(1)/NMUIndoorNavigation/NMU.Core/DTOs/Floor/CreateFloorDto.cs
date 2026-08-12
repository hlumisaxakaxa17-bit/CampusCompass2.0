using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.DTOs.Floor;

public class CreateFloorDto
{
    [Required]
    public int Number { get; set; }

    [Required]
    public int BuildingId { get; set; }
}
