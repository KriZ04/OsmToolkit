using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization.Xml
{
    public class XmlFormat : IOsmSerializer, IOsmDeserializer
    {
        public string Serialize(OsmData data) => new OsmXmlSerializer().Serialize(data);
        public OsmData Deserialize(string input) => new OsmXmlDeserializer().Deserialize(input);
    }
}
