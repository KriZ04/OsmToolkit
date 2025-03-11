using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit
{
    public class OsmData
    {
        public List<Node> Nodes {  get; set; }
        public List<Way> Ways {  get; set; }
        public List<Relation> Relations { get; set; }
    }
}
