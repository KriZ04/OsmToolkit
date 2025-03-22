using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit
{
    /// <summary>
    /// 
    /// </summary>
    public class OsmData
    {
        /// <summary>
        /// 
        /// </summary>
        public List<Node> Nodes { get; set; } = new();
        /// <summary>
        /// 
        /// </summary>
        public List<Way> Ways { get; set; } = new();
        /// <summary>
        /// 
        /// </summary>
        public List<Relation> Relations { get; set; } = new();
        /// <summary>
        /// 
        /// </summary>
        public OsmData() { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodes"></param>
        /// <param name="ways"></param>
        /// <param name="relations"></param>
        public OsmData(IEnumerable<Node>? nodes, IEnumerable<Way>? ways, IEnumerable<Relation>? relations)
        {
            if (nodes != null) Nodes.AddRange(nodes);
            if (ways != null) Ways.AddRange(ways);
            if (relations != null) Relations.AddRange(relations);
        }
    }
}
