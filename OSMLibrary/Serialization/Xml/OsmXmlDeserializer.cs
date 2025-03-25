using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

[assembly: InternalsVisibleTo("OsmToolkitTests")]

namespace OsmToolkit.Serialization.Xml
{
    internal class OsmXmlDeserializer : IOsmXmlDeserializer
    {
        public async Task<OsmData> DeserializeAsync(string input, CancellationToken cancellationToken = default)
        {
            using var stringReader = new StringReader(input);
            return await DeserializeWithReaderAsync(stringReader, cancellationToken);
        }

        public async Task<OsmData> DeserializeFromFileAsync(string path, CancellationToken cancellationToken = default)
        {
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);
            using var reader = new StreamReader(stream);
            return await DeserializeWithReaderAsync(reader, cancellationToken);
        }

        public async Task<OsmData> DeserializeFromStreamAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            using var reader = new StreamReader(stream, leaveOpen: true);
            return await DeserializeWithReaderAsync(reader, cancellationToken);
        }

        private async Task<OsmData> DeserializeWithReaderAsync(TextReader reader, CancellationToken cancellationToken = default)
        {
            var nodes = new List<Node>();
            var ways = new List<Way>();
            var relations = new List<Relation>();

            OsmHeader? header = null;
            OsmCoordinateBounds? bounds = null;

            XmlReaderSettings xmlReaderSettings = new XmlReaderSettings 
            {
                Async = true
            };

            using var xmlReader = XmlReader.Create(reader, xmlReaderSettings);

            while (await xmlReader.ReadAsync().ConfigureAwait(false))
            {
                if(xmlReader.NodeType == XmlNodeType.Element)
                {
                    switch(xmlReader.Name)
                    {
                        case "osm":
                            cancellationToken.ThrowIfCancellationRequested();
                            header = ParseOsmHeader(xmlReader);
                            break;

                        case "bounds":
                            cancellationToken.ThrowIfCancellationRequested();
                            bounds = ParseBounds(xmlReader);
                            break;

                        case "node":
                            cancellationToken.ThrowIfCancellationRequested();
                            var node = ParseNode(xmlReader);
                            nodes.Add(node);
                            break;

                        case "way":
                            cancellationToken.ThrowIfCancellationRequested();
                            var way = ParseWay(xmlReader);
                            ways.Add(way);
                            break;

                        case "relation":
                            cancellationToken.ThrowIfCancellationRequested();
                            var relation = ParseRelation(xmlReader);
                            relations.Add(relation);
                            break;
                    }
                }
            }

            if(header is null)
            {
                throw new InvalidOperationException("<osm> header element not found.");
            }
            if(bounds is null)
            {
                throw new InvalidOperationException("<bounds> element not found.");
            }
            return new OsmData(header, bounds, nodes, ways, relations);
        }

        private Relation ParseRelation(XmlReader xmlReader)
        {
            throw new NotImplementedException();
        }

        private Way ParseWay(XmlReader xmlReader)
        {
            throw new NotImplementedException();
        }

        private static Node ParseNode(XmlReader xmlReader)
        {
            var (id, visible, version, changeset, timestamp, user) = ParseCommonEntityValues(xmlReader);

            if (!double.TryParse(xmlReader.GetAttribute("lat"), CultureInfo.InvariantCulture, out var lat))
                throw new InvalidDataException("Missing or invalid 'lat' attribute in <node>.");

            if (!double.TryParse(xmlReader.GetAttribute("lon"), CultureInfo.InvariantCulture, out var lon))
                throw new InvalidDataException("Missing or invalid 'lon' attribute in <node>.");


            var node = new Node(id, visible, version, changeset, timestamp, user, lat, lon);
            return node;
        }
        private static (long id, bool visible, int version, long changeset, DateTime timestamp, User user) ParseCommonEntityValues(XmlReader xmlReader)
        {
            if (!long.TryParse(xmlReader.GetAttribute("id"), CultureInfo.InvariantCulture, out var id))
                throw new InvalidDataException($"Missing or invalid '{nameof(id)}' attribute in <{xmlReader.Name}>.");
            if (!bool.TryParse(xmlReader.GetAttribute("visible"), out var visible))
                throw new InvalidDataException($"Missing or invalid '{nameof(visible)}' attribute in <{xmlReader.Name}>.");

            if (!int.TryParse(xmlReader.GetAttribute("version"), CultureInfo.InvariantCulture, out var version))
                throw new InvalidDataException($"Missing or invalid '{nameof(version)}' attribute in <{xmlReader.Name}>.");
            if (!long.TryParse(xmlReader.GetAttribute("changeset"), CultureInfo.InvariantCulture, out var changeset))
                throw new InvalidDataException($"Missing or invalid '{nameof(changeset)}' attribute in <{xmlReader.Name}>.");
            if (!DateTime.TryParse(xmlReader.GetAttribute("timestamp"), CultureInfo.InvariantCulture, out var timestamp))
                throw new InvalidDataException($"Missing or invalid '{nameof(timestamp)}' attribute in <{xmlReader.Name}>.");
            var userName = xmlReader.GetAttribute("user")?? throw new InvalidDataException($"Missing 'user' attribute in <{xmlReader.Name}>");
            if (!long.TryParse(xmlReader.GetAttribute("uid"), CultureInfo.InvariantCulture, out var uid))
                throw new InvalidDataException($"Missing or invalid '{nameof(uid)}' attribute in <{xmlReader.Name}>.");
            User user = new User(uid, userName);

            return (id, visible, version, changeset, timestamp, user);

        }
        private static KeyValuePair<string, string> ParseTag(XmlReader xmlReader)
        {
            throw new NotImplementedException();
        }

        private static OsmHeader ParseOsmHeader(XmlReader xmlReader)
        {
            var version = double.TryParse(xmlReader.GetAttribute("version"), CultureInfo.InvariantCulture, out var v) ? v : 0;

            var generator = xmlReader.GetAttribute("generator");
            var copyright = xmlReader.GetAttribute("copyright");
            var attribution = xmlReader.GetAttribute("attribution");
            var license = xmlReader.GetAttribute("license");

            return new OsmHeader(version, generator, copyright, attribution, license);
        }
        private static OsmCoordinateBounds ParseBounds(XmlReader xmlReader)
        {
            if (!double.TryParse(xmlReader.GetAttribute("minlat"), CultureInfo.InvariantCulture, out var minLat))
                throw new InvalidDataException("Missing or invalid 'minlat' attribute in <bounds>.");

            if (!double.TryParse(xmlReader.GetAttribute("maxlat"), CultureInfo.InvariantCulture, out var maxLat))
                throw new InvalidDataException("Missing or invalid 'maxlat' attribute in <bounds>.");

            if (!double.TryParse(xmlReader.GetAttribute("minlon"), CultureInfo.InvariantCulture, out var minLon))
                throw new InvalidDataException("Missing or invalid 'minlon' attribute in <bounds>.");

            if (!double.TryParse(xmlReader.GetAttribute("maxlon"), CultureInfo.InvariantCulture, out var maxLon))
                throw new InvalidDataException("Missing or invalid 'maxlon' attribute in <bounds>.");

            return new OsmCoordinateBounds(minLat, minLon, maxLat, maxLon);
        }
    }
}
