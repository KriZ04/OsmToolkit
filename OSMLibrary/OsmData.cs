using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit
{
    /// <summary>
    /// Contains lists including all <see cref="Node"/>, <see cref="Way"/> and <see cref="Relation"/> instances registered from OSM-sources.
    /// </summary>
    public class OsmData
    {
        public OsmHeader Header { get; set; }
        public OsmFileCoordinateBounds Bounds { get; set; }
        /// <summary>
        /// List of registered <see cref="Node"/> instances.
        /// </summary>
        public List<Node> Nodes { get; set; } = new();
        /// <summary>
        /// List of registered <see cref="Way"/> instances.
        /// </summary>
        public List<Way> Ways { get; set; } = new();
        /// <summary>
        /// List of registered <see cref="Relation"/> instances.
        /// </summary>
        public List<Relation> Relations { get; set; } = new();

        /// <summary>
        /// Initializes a new <see cref="OsmData"/> object without any registered instances.
        /// </summary>
        /// <param name="header"></param>
        /// <param name="bounds"></param>
        public OsmData(OsmHeader header, OsmFileCoordinateBounds bounds) 
        {
            if (header is null)
                throw new ArgumentNullException(nameof(header), $"{nameof(header)} cannot be null, must be defined for OSM-data.");
            if (bounds is null)
                throw new ArgumentNullException(nameof(bounds), $"{nameof(bounds)} cannot be null, must be defined for OSM-data.");

            Header = header;
            Bounds = bounds;
        }

        /// <summary>
        /// Initializes a new <see cref="OsmData"/> object with registered instances of class types <see cref="Node"/>, <see cref="Way"/> and <see cref="Relation"/>.
        /// </summary>
        /// <param name="header"></param>
        /// <param name="bounds"></param>
        /// <param name="nodes">List of <see cref="Node"/> instances, can be <c>null</c>.</param>
        /// <param name="ways">List of <see cref="Way"/> instances, can be <c>null</c>.</param>
        /// <param name="relations">List of <see cref="Relation"/> instances, can be <c>null</c>.</param>
        public OsmData(OsmHeader header, OsmFileCoordinateBounds bounds, IEnumerable<Node>? nodes, IEnumerable<Way>? ways, IEnumerable<Relation>? relations)
            : this(header, bounds)
        {  
            if (nodes != null) Nodes.AddRange(nodes);
            if (ways != null) Ways.AddRange(ways);
            if (relations != null) Relations.AddRange(relations);
        }
    }
}
