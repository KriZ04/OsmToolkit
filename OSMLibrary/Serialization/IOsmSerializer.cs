using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization
{
    public interface IOsmSerializer
    {
        Task<string> SerializeAsync(OsmData data, CancellationToken cancellationToken = default);
        Task<bool> SerializeToFileAsync(OsmData data, string path, CancellationToken cancellationToken = default);
        Task<bool> SerializeToStreamAsync(OsmData data, Stream stream, CancellationToken cancellationToken = default);
    }

    public interface IOsmXmlSerializer : IOsmSerializer;
}
