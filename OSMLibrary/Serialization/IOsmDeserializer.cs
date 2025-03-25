using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    public interface IOsmDeserializer
    {
        Task<OsmData> DeserializeAsync(string input, CancellationToken cancellationToken = default);
        Task<OsmData> DeserializeFromStreamAsync(Stream stream, CancellationToken cancellationToken = default);
        Task<OsmData> DeserializeFromFileAsync(string path, CancellationToken cancellationToken = default);
    }
    public interface IOsmXmlDeserializer : IOsmDeserializer;
}
