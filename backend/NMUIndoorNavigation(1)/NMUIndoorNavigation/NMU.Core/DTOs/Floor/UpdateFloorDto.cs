using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.DTOs.Floor;

public class UpdateFloorDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public int Number { get; set; }

    [Required]
    public int BuildingId { get; set; }
}
