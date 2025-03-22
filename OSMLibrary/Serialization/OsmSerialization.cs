using OsmToolkit.Serialization.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    /// <summary>
    /// "Entry point"
    /// </summary>
    public static class OsmSerialization
    {
        public static XmlFormat Xml => new();
    }
}
