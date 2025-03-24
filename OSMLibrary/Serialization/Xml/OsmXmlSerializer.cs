using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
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
        private async Task<bool> SerializeWithWriterAsync(OsmData data, TextWriter writer, CancellationToken cancellationToken)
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

            foreach(var node in data.Nodes)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await WriteNode(node, xmlWriter);
            }



            await xmlWriter.WriteEndElementAsync(); //osmHeader
            await xmlWriter.WriteEndDocumentAsync();

            await writer.FlushAsync();

            return true;

        }
        private OsmData SortOsmData(OsmData data)
        {



            return data;
        }
        private static async Task<XmlWriter> WriteOsmHeadear(OsmData data, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "osm", null);
            await xmlWriter.WriteAttributeStringAsync(null, "version", null, data.Header.Version.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "generator", null, data.Header.Generator);
            await xmlWriter.WriteAttributeStringAsync(null, "copyright", null, data.Header.Copyright);
            await xmlWriter.WriteAttributeStringAsync(null, "attribution", null, data.Header.Attribution);
            await xmlWriter.WriteAttributeStringAsync(null, "license", null, data.Header.License);
            return xmlWriter;
        }
        private static async Task<XmlWriter> WriteOsmFileBounds(OsmData data, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "bounds", null);
            await xmlWriter.WriteAttributeStringAsync(null, "minlat", null, data.Bounds.MinimumLatitude.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "minlon", null, data.Bounds.MaximumLatitude.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "maxlat", null, data.Bounds.MinimumLongitude.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "maxlon", null, data.Bounds.MaximumLongitude.ToString());
            await xmlWriter.WriteEndElementAsync();
            return xmlWriter;
        }
        private static async Task<XmlWriter> WriteNode(Node node, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "node", null);
            //Write the node attrbts



            foreach(var tag in node.Tags)
            {
                await WriteTag(tag, xmlWriter);
            }

            await xmlWriter.WriteEndElementAsync();
            throw new NotImplementedException();
            return xmlWriter;
        }
        private static async Task<XmlWriter> WriteTag(KeyValuePair<string, string> tag, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "tag", null);
            await xmlWriter.WriteAttributeStringAsync(null, "k", null, tag.Key);
            await xmlWriter.WriteAttributeStringAsync(null, "v", null, tag.Value);
            await xmlWriter.WriteEndElementAsync();
            return xmlWriter;
        }
    }
}
