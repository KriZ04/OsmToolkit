using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Dto
{
    internal class OsmDataDto
    {
        public HeaderDto Header { get; set; } = new();
        public OsmCoordinateBoundsDto Bounds { get; set; } = new();
        public List<NodeDto> Nodes { get; set; } = new();
        public List<WayDto> Ways { get; set; } = new();
        public List<RelationDto> Relations { get; set; } = new();

        public OsmData ToDomain()
        {
            var header = new OsmHeader(
                Header.Version,
                Header.Generator,
                Header.Copyright,
                Header.Attribution,
                Header.License);

            var bounds = new OsmCoordinateBounds(
                Bounds.Minlat,
                Bounds.Minlon,
                Bounds.Maxlat,
                Bounds.Maxlon);

            var nodes = Nodes.Select(n =>  n.ToDomain());
            var ways = Ways.Select(w =>  w.ToDomain());
            var relations = Relations.Select(r =>  r.ToDomain());

            return new OsmData(header, bounds, nodes, ways, relations);
        }
    }
}
