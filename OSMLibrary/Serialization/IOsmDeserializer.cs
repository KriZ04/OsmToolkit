using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    public interface IOsmDeserializer
    {
        OsmData Deserialize(string input);
        OsmData Deserialize(Stream stream);
        OsmData DeserializeFile(string path);
    }
    public interface IOsmXmlDeserializer : IOsmDeserializer;
}
