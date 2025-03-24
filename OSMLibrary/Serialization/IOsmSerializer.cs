using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    public interface IOsmSerializer
    {
        Task<string> SerializeAsync(OsmData data);
        Task<bool> SerializeToFileAsync(OsmData data, string path);
        Task<bool> SerializeToStreamAsync(OsmData data, Stream stream);
    }

    public interface IOsmXmlSerializer : IOsmSerializer;
}
