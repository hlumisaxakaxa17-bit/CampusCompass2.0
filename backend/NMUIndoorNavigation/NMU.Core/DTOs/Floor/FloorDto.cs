using System;
using System.Collections.Generic;
using System.Text;

 namespace NMU.Core.DTOs.Floor;

    public class FloorDto
    {
        public int Id { get; set; }
        public int Number { get; set; }

        public int BuildingId { get; set; }
        public string BuildingName { get; set; } = string.Empty;
    }

