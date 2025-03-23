using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    public interface IOsmSerializer
    {
        string Serialize(OsmData data);
        void SerializeToFile(OsmData data, string path);
        void Serialize(OsmData data, Stream stream);
    }

    public interface IOsmXmlSerializer : IOsmSerializer;
}
