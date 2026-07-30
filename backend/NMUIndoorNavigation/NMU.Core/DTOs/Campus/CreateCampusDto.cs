using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.DTOs.Campus;

public class CreateCampusDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
