using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace OsmToolkit.Serialization.Xml
{
    internal class OsmXmlSerializer : IOsmXmlSerializer
    {
        public async Task<string> SerializeAsync(OsmData data)
        {
            using var stringWriter = new StringWriter();
            SerializeWithWriterAsync(data, stringWriter);
            return stringWriter.ToString();
          
        }
        public async Task<bool> SerializeToFileAsync(OsmData data, string path) 
        {
            using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Write);
            using var writer = new StreamWriter(fileStream);
            return SerializeWithWriterAsync(data, writer);
        }
        public async Task<bool> SerializeToStreamAsync(OsmData data, Stream stream)
        {
            using var writer = new StreamWriter(stream, leaveOpen: true);
            return SerializeWithWriterAsync(data, writer);
        }
        private async Task<bool> SerializeWithWriterAsync(OsmData data, TextWriter writer)
        {
            data = SortOsmData(data);
            var settings = new XmlWriterSettings
            {
                Indent = true,
                Async = true
            };


            using var xmlWriter = XmlWriter.Create(writer, settings);

            await xmlWriter.WriteStartDocumentAsync();

            await WriteOsmHeadear(data, xmlWriter);
            await WriteOsmFileBounds(data, xmlWriter);

            foreach()

            
        }
        private static async Task<XmlWriter> WriteOsmHeadear(OsmData data, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "osm", null);
            await xmlWriter.WriteAttributeStringAsync(null, "version", null, data.OsmHeader.Version);
            await xmlWriter.WriteAttributeStringAsync(null, "", null, data.OsmHeader.);
        }
        private static async Task<XmlWriter> WriteOsmFileBounds(OsmData data, XmlWriter xmlWriter)
        {
            await xmlWriter.
        }
        private OsmData SortOsmData(OsmData data)
        {



            return data;
        }
    }
}
