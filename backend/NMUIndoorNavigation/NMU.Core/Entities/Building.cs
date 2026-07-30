using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace NMU.Core.Entities;

public class Building : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int CampusId { get; set; }

    public Campus Campus { get; set; } = null!;

    public ICollection<Floor> Floors { get; set; } = new List<Floor>();
}
