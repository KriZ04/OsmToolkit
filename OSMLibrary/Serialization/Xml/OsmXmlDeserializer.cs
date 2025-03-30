using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OsmToolkit.Models;
using OsmToolkit.Models.Enums;
using OsmToolkit.Serialization.IO;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

[assembly: InternalsVisibleTo("OsmToolkitTests")]

namespace OsmToolkit.Serialization.Xml
{
    /// <summary>
    /// Provides functionality for deserializing OSM XML data into <see cref="OsmData"/> objects.
    /// </summary>
    internal class OsmXmlDeserializer : IOsmXmlDeserializer
    {
        private readonly ILogger<OsmXmlDeserializer> _logger;
        private readonly IFileProvider _fileProvider;
        /// <summary>
        /// Initializes a new instance of <see cref="OsmXmlDeserializer"/> class with optional logging and file access support.
        /// </summary>
        /// <param name="logger">An optional logger for diagnostics. If not provided, a <see cref="Microsoft.Extensions.Logging.Abstractions.NullLogger{T}"/> is used.</param>
        /// <param name="fileProvider">An optional file provider used to open input streams. If not provided, a default <see cref="FileProvider"/> implementation is used.</param>
        public OsmXmlDeserializer(ILogger<OsmXmlDeserializer>? logger = null, IFileProvider? fileProvider = null)
        {
            _logger = logger ?? new NullLogger<OsmXmlDeserializer>();
            _fileProvider = fileProvider ?? new FileProvider();
        }
        /// <summary>
        /// Asynchronously deserializes OSM XML content from a string.
        /// </summary>
        /// <param name="input">A string containing valid OSM XML data.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="OsmData"/> object representing the deserialized OSM data.</returns>
        public async Task<OsmData> DeserializeAsync(string input, CancellationToken cancellationToken = default)
        {
            using var stringReader = new StringReader(input);
            return await DeserializeWithReaderAsync(stringReader, cancellationToken);
        }
        /// <summary>
        /// Asynchronously deserializes OSM XML data from the specified file path.
        /// </summary>
        /// <param name="path">The path to the .osm or .xml file to deserialize.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="OsmData"/> object representing the deserialized OSM data.</returns>
        /// <exception cref="T:System.NotSupportedException"><paramref name="path" /> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in a non-NTFS environment.</exception>
        /// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <see cref="FileStreamOptions.Mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
        /// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.
        ///  -or-
        ///  The stream has been closed.
        ///  -or-
        ///  The disk was full (when <see cref="FileStreamOptions.PreallocationSize" /> was provided and <paramref name="path" /> was pointing to a regular file).
        ///  -or-
        ///  The file was too large (when <see cref="FileStreamOptions.PreallocationSize" /> was provided and <paramref name="path" /> was pointing to a regular file).</exception>
        /// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
        /// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
        /// <exception cref="T:System.UnauthorizedAccessException">The <see cref="FileStreamOptions.Access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <see cref="FileStreamOptions.Access" />  is <see cref="FileAccess.Write" /> or <see cref="FileAccess.ReadWrite" /> and the file or directory is set for read-only access.
        ///  -or-
        /// <see cref="F:System.IO.FileOptions.Encrypted" /> is specified for <see cref="FileStreamOptions.Options" /> , but file encryption is not supported on the current platform.</exception>
        /// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
        /// <exception cref="ArgumentException">Thrown when the file extension is not 'osm' or 'xml'.</exception>
        public async Task<OsmData> DeserializeFromFileAsync(string path, CancellationToken cancellationToken = default)
        {
            var fileExtension = path.Split('.').Last();

            if (fileExtension != "osm" && fileExtension != "xml")
            {
                throw new ArgumentException($"{fileExtension} is invalid file format, must be 'osm' or 'xml'.", nameof(fileExtension));
            }

            await using var stream = await _fileProvider.OpenReadAsync(path, cancellationToken);
            using var reader = new StreamReader(stream);
            return await DeserializeWithReaderAsync(reader, cancellationToken);
        }
        /// <summary>
        /// Asynchronously deserializes OSM XML data from a stream.
        /// </summary>
        /// <param name="stream">A readable <see cref="Stream"/> containing OSM XML data.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="OsmData"/> object representing the deserialized OSM data.</returns>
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
                            var node = await ParseNodeAsync(xmlReader, cancellationToken);
                            nodes.Add(node);
                            break;

                        case "way":
                            cancellationToken.ThrowIfCancellationRequested();
                            var way = await ParseWayAsync(xmlReader, cancellationToken);
                            ways.Add(way);
                            break;

                        case "relation":
                            cancellationToken.ThrowIfCancellationRequested();
                            var relation = await ParseRelationAsync(xmlReader, cancellationToken);
                            relations.Add(relation);
                            break;
                    }
                }
            }

            if (header is null)
            {
                throw new InvalidOperationException("<osm> header element not found.");
            }
            if (bounds is null)
            {
                throw new InvalidOperationException("<bounds> element not found.");
            }


            return new OsmData(header, bounds, nodes, ways, relations);
        }

        private async Task<Relation> ParseRelationAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            var (id, visible, version, changeset, timestamp, user) = ParseCommonEntityValues(xmlReader);

            var members = new List<Member>();
            var tags = new Dictionary<string, string>();

            if (!xmlReader.IsEmptyElement)
            {
                while (await xmlReader.ReadAsync().ConfigureAwait(false))
                {
                    if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "relation")
                        break;

                    if (xmlReader.NodeType == XmlNodeType.Element)
                    {
                        switch (xmlReader.Name)
                        {
                            case "member":
                                cancellationToken.ThrowIfCancellationRequested();
                                var member = ParseMember(xmlReader);
                                members.Add(member);
                                break;

                            case "tag":
                                cancellationToken.ThrowIfCancellationRequested();
                                var tag = ParseTag(xmlReader);
                                tags.Add(tag.Key, tag.Value);
                                break;
                        }
                    }
                }
            }

            var relation = new Relation(id, visible, version, changeset, timestamp, user, members, tags);

            return relation;
        }

        private async Task<Way> ParseWayAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            var (id, visible, version, changeset, timestamp, user) = ParseCommonEntityValues(xmlReader);

            var nodeRefs = new List<long>();
            var tags = new Dictionary<string, string>();

            if (!xmlReader.IsEmptyElement)
            {
                while (await xmlReader.ReadAsync().ConfigureAwait(false))
                {
                    if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "way")
                        break;

                    if (xmlReader.NodeType == XmlNodeType.Element)
                    {
                        switch (xmlReader.Name)
                        {
                            case "nd":
                                cancellationToken.ThrowIfCancellationRequested();
                                var nodeRef = ParseNodeRef(xmlReader);
                                nodeRefs.Add(nodeRef);
                                break;

                            case "tag":
                                cancellationToken.ThrowIfCancellationRequested();
                                var tag = ParseTag(xmlReader);
                                tags.Add(tag.Key, tag.Value);
                                break;
                        }
                    }
                }
            }

            var Way = new Way(id, visible, version, changeset, timestamp, user, nodeRefs, tags);

            return Way;
        }

        private static long ParseNodeRef(XmlReader xmlReader)
        {
            var refId = ParseRequiredAttribute<long>(xmlReader, "ref");

            return refId;
        }

        private async Task<Node> ParseNodeAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            var (id, visible, version, changeset, timestamp, user) = ParseCommonEntityValues(xmlReader);

            var lon = ParseRequiredAttribute<double>(xmlReader, "lon");
            var lat = ParseRequiredAttribute<double>(xmlReader, "lat");
            var tags = new Dictionary<string, string>();

            if (!xmlReader.IsEmptyElement)
            {
                while (await xmlReader.ReadAsync().ConfigureAwait(false))
                {
                    if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Name == "node")
                        break;

                    if (xmlReader.NodeType == XmlNodeType.Element)
                    {
                        if (xmlReader.Name == "tag")
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            var tag = ParseTag(xmlReader);
                            tags.Add(tag.Key, tag.Value);

                        }
                    }
                }
            }

            var node = new Node(id, visible, version, changeset, timestamp, user, lat, lon, tags);
            return node;
        }
        private static (long id, bool visible, int version, long changeset, DateTime timestamp, User user) ParseCommonEntityValues(XmlReader xmlReader)
        {
            var id = ParseRequiredAttribute<long>(xmlReader, "id");
            var visible = ParseRequiredAttribute<bool>(xmlReader, "visible");
            var version = ParseRequiredAttribute<int>(xmlReader, "version");
            var changeset = ParseRequiredAttribute<long>(xmlReader, "changeset");
            var timestamp = ParseRequiredAttribute<DateTime>(xmlReader, "timestamp");

            var userName = xmlReader.GetAttribute("user") ?? throw new InvalidDataException($"Missing 'user' attribute in <{xmlReader.Name}>");

            long uid = ParseRequiredAttribute<long>(xmlReader, "uid");
            User user = new User(uid, userName);

            return (id, visible, version, changeset, timestamp, user);

        }
        private static KeyValuePair<string, string> ParseTag(XmlReader xmlReader)
        {
            var key = xmlReader.GetAttribute("k");
            var value = xmlReader.GetAttribute("v") ?? string.Empty;

            if (string.IsNullOrEmpty(key))
                throw new InvalidDataException();

            return new KeyValuePair<string, string>(key, value);
        }

        private static Member ParseMember(XmlReader xmlReader)
        {
            ReferenceType type = ParseRequiredAttribute<ReferenceType>(xmlReader, "type");
            var refId = ParseRequiredAttribute<long>(xmlReader, "ref");
            var role = xmlReader.GetAttribute("role");

            return new Member(type, refId, role);
        }

        private static OsmHeader ParseOsmHeader(XmlReader xmlReader)
        {
            var version = ParseRequiredAttribute<double>(xmlReader, "version");

            var generator = xmlReader.GetAttribute("generator");
            var copyright = xmlReader.GetAttribute("copyright");
            var attribution = xmlReader.GetAttribute("attribution");
            var license = xmlReader.GetAttribute("license");

            return new OsmHeader(version, generator, copyright, attribution, license);
        }
        private static OsmCoordinateBounds ParseBounds(XmlReader xmlReader)
        {
            var minLat = ParseRequiredAttribute<double>(xmlReader, "minlat");
            var minLon = ParseRequiredAttribute<double>(xmlReader, "minlon");
            var maxLat = ParseRequiredAttribute<double>(xmlReader, "maxlat");
            var maxLon = ParseRequiredAttribute<double>(xmlReader, "maxlon");

            return new OsmCoordinateBounds(minLat, minLon, maxLat, maxLon);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="xmlReader"></param>
        /// <param name="attributeName"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException">Thrown if missing attribute or if invalid format.</exception>
        /// <exception cref="NotSupportedException"></exception>
        private static T ParseRequiredAttribute<T>(XmlReader xmlReader, string attributeName)
        {

            var raw = xmlReader.GetAttribute(attributeName);
            var nodeName = xmlReader.Name;

            if (string.IsNullOrWhiteSpace(raw))
                throw new InvalidDataException($"Missing or invalid '{attributeName}' attribute in <{nodeName}>.");

            return ParseValue<T>(raw, attributeName, nodeName);

        }
        private static T ParseValue<T>(string raw, string attributeName, string nodeName)
        {
            try
            {
                if (typeof(T) == typeof(int))
                    return (T)(object)int.Parse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture);

                if (typeof(T) == typeof(long))
                    return (T)(object)long.Parse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture);

                if (typeof(T) == typeof(bool))
                    return (T)(object)bool.Parse(raw);

                if (typeof(T) == typeof(decimal))
                    return (T)(object)decimal.Parse(raw, NumberStyles.Float, CultureInfo.InvariantCulture);

                if (typeof(T) == typeof(double))
                    return (T)(object)double.Parse(raw, NumberStyles.Float, CultureInfo.InvariantCulture);

                if (typeof(T) == typeof(DateTime))
                    return (T)(object)DateTime.Parse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
                if (typeof(T) == typeof(ReferenceType))
                    return (T)(object)Enum.Parse<ReferenceType>(raw, true);
                    

                throw new NotSupportedException($"Type '{typeof(T).Name}' is not supported.");
            }
            catch (FormatException)
            {
                throw new InvalidDataException($"Invalid format for '{attributeName}' in <{nodeName}>.");
            }
        }
    }
}
