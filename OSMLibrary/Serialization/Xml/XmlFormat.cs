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
        public void Serialize(OsmData data, string path) => new OsmXmlSerializer().Serialize(data, path);
        public void Serialize(OsmData data, Stream stream) => new OsmXmlSerializer().Serialize(data, stream);

        public OsmData Deserialize(string input) => new OsmXmlDeserializer().Deserialize(input);
        public OsmData DeserializeFile(string path) => new OsmXmlDeserializer().DeserializeFile(path);
        public OsmData Deserialize(Stream stream) => new OsmXmlDeserializer().Deserialize(stream);
    }
}
