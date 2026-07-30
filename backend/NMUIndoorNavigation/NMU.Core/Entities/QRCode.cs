using System;
using System.Collections.Generic;
using System.Text;

namespace NMU.Core.Entities
{
    public class QRCode : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public int NavigationNodeId { get; set; }
        public NavigationNode NavigationNode { get; set; } = null!;
    }
}
