using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Dto
{
    internal class HeaderDto
    {
        public double Version { get; set; }
        public string Generator { get; set; }
        public string Copyright { get; set; }
        public string Attribution { get; set; }
        public string License { get; set; }
    }
}
