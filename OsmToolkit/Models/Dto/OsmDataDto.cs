using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Dto
{
    internal class OsmDataDto
    {
        public HeaderDto Header { get; set; }
        public OsmCoordinateBoundsDto Bounds { get; set; }
        public List<NodeDto>? Nodes { get; set; }
        public List<WayDto>? Ways { get; set; }
        public List<RelationDto>? Relations { get; set; }
    }
}
