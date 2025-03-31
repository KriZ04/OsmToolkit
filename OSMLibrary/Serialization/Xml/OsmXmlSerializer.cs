using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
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
using System.Xml.Linq;

namespace OsmToolkit.Serialization.Xml
{
    /// <summary>
    /// Provides functionality for serializing<see cref="OsmData"/> objects to OSM-compatible XML format.
    /// </summary>
    internal class OsmXmlSerializer : IOsmXmlSerializer
    {
        private readonly ILogger<OsmXmlSerializer> _logger;
        /// <summary>
        /// Initializes a new instance of the <see cref="OsmXmlSerializer"/> class with optional logging.
        /// </summary>
        /// <param name="logger">n optional logger for diagnostic or debug output. If null, a <see cref="NullLogger{T}"/> is used.</param>
        public OsmXmlSerializer(ILogger<OsmXmlSerializer>? logger = null)
        {
            _logger = logger ?? new NullLogger<OsmXmlSerializer>();
        }
        /// <summary>
        /// Asynchronously serializes the given <see cref="OsmData"/> object to an XML string.
        /// </summary>
        /// <param name="data">The OSM data to serialize.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A string containing the serialized OSM XML.</returns>
        public async Task<string> SerializeAsync(OsmData data, CancellationToken cancellationToken = default)
        {
            using var stringWriter = new StringWriter();
            await SerializeWithWriterAsync(data, stringWriter, cancellationToken);
            return stringWriter.ToString();
        }
        /// <summary>
        /// Asynchronously serializes the given <see cref="OsmData"/> object and writes the XML to a file.
        /// </summary>
        /// <param name="data">The OSM data to serialize.</param>
        /// <param name="path">The path to the file to write to.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <exception cref="T:System.NotSupportedException"><paramref name="path"/> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in a non-NTFS environment.</exception>
        /// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <see cref="FileStreamOptions.Mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path"/> does not exist. The file must already exist in these modes.</exception>
        /// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew"/> when the file specified by <paramref name="path"/> already exists, occurred.
        ///  -or-
        ///  The stream has been closed.
        ///  -or-
        ///  The disk was full (when <see cref="FileStreamOptions.PreallocationSize"/> was provided and <paramref name="path"/> was pointing to a regular file).
        ///  -or-
        ///  The file was too large (when <see cref="FileStreamOptions.PreallocationSize" /> was provided and <paramref name="path"/> was pointing to a regular file).</exception>
        /// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
        /// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
        /// <exception cref="T:System.UnauthorizedAccessException">The <see cref="FileStreamOptions.Access"/> requested is not permitted by the operating system for the specified <paramref name="path"/>, such as when <see cref="FileStreamOptions.Access"/>  is <see cref="FileAccess.Write"/> or <see cref="FileAccess.ReadWrite"/> and the file or directory is set for read-only access.
        ///  -or-
        /// <see cref="F:System.IO.FileOptions.Encrypted" /> is specified for <see cref="FileStreamOptions.Options"/> , but file encryption is not supported on the current platform.</exception>
        /// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
        public async Task SerializeToFileAsync(OsmData data, string path, CancellationToken cancellationToken = default) 
        {
            using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Write);
            using var writer = new StreamWriter(fileStream);
            await SerializeWithWriterAsync(data, writer, cancellationToken);
        }
        /// <summary>
        /// Asynchronously serializes the given <see cref="OsmData"/> object and writes the XML to the provided stream.
        /// </summary>
        /// <param name="data">The OSM data to serialize.</param>
        /// <param name="stream">The stream to write the XML output to.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        public async Task SerializeToStreamAsync(OsmData data, Stream stream, CancellationToken cancellationToken = default)
        {
            using var writer = new StreamWriter(stream, leaveOpen: true);
            await SerializeWithWriterAsync(data, writer, cancellationToken);
        }

        private async Task SerializeWithWriterAsync(OsmData data, TextWriter writer, CancellationToken cancellationToken)
        {
            //data = SortOsmData(data);
            var settings = new XmlWriterSettings
            {
                Indent = true,
                Async = true
            };


            using var xmlWriter = XmlWriter.Create(writer, settings);

            await xmlWriter.WriteStartDocumentAsync();

            await WriteOsmHeader(data, xmlWriter);
            await WriteOsmFileBounds(data, xmlWriter);

            foreach(var node in data.Nodes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await WriteNode(node, xmlWriter);
            }

            foreach(var way in data.Ways)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await WriteWay(way, xmlWriter);
            }

            foreach(var relation in data.Relations)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await WriteRelation(relation, xmlWriter);
            }


            await xmlWriter.WriteEndElementAsync(); // osmHeader
            await xmlWriter.WriteEndDocumentAsync();

            await writer.FlushAsync();
        }
        private static async Task WriteOsmHeader(OsmData data, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "osm", null);
            await xmlWriter.WriteAttributeStringAsync(null, "version", null, data.Header.Version.ToString(CultureInfo.InvariantCulture));
            await xmlWriter.WriteAttributeStringAsync(null, "generator", null, data.Header.Generator);
            await xmlWriter.WriteAttributeStringAsync(null, "copyright", null, data.Header.Copyright);
            await xmlWriter.WriteAttributeStringAsync(null, "attribution", null, data.Header.AttributionUrl);
            await xmlWriter.WriteAttributeStringAsync(null, "license", null, data.Header.LicenseUrl);
        }
        private static async Task WriteOsmFileBounds(OsmData data, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "bounds", null);
            await xmlWriter.WriteAttributeStringAsync(null, "minlat", null, data.Bounds.MinimumLatitude.ToString(CultureInfo.InvariantCulture));
            await xmlWriter.WriteAttributeStringAsync(null, "minlon", null, data.Bounds.MaximumLatitude.ToString(CultureInfo.InvariantCulture));
            await xmlWriter.WriteAttributeStringAsync(null, "maxlat", null, data.Bounds.MinimumLongitude.ToString(CultureInfo.InvariantCulture));
            await xmlWriter.WriteAttributeStringAsync(null, "maxlon", null, data.Bounds.MaximumLongitude.ToString(CultureInfo.InvariantCulture));
            await xmlWriter.WriteEndElementAsync();
        }
        private static async Task WriteNode(Node node, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "node", null);
            await xmlWriter.WriteAttributeStringAsync(null, "id", null, node.Id.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "visible", null, node.Visible.ToString().ToLowerInvariant());
            await xmlWriter.WriteAttributeStringAsync(null, "version", null, node.Version.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "changeset", null, node.ChangeSet.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "timestamp", null, node.Timestamp.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            await xmlWriter.WriteAttributeStringAsync(null, "user", null, node.User.Name.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "uid", null, node.User.Id.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "lat", null, node.Latitude.ToString(CultureInfo.InvariantCulture));
            await xmlWriter.WriteAttributeStringAsync(null, "lon", null, node.Longitude.ToString(CultureInfo.InvariantCulture));


            // Husk å sjekk at ingen error hvis tag er empty!!!!------
            // Tror denne skal funke, men sjekk i test
            if (node.Tags.Count > 0)
            {
                foreach (var tag in node.Tags)
                {
                    await WriteTag(tag, xmlWriter);
                }
            }

            await xmlWriter.WriteEndElementAsync();
        }
        private static async Task WriteWay(Way way, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "way", null);
            await xmlWriter.WriteAttributeStringAsync(null, "id", null, way.Id.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "visible", null, way.Visible.ToString().ToLowerInvariant());
            await xmlWriter.WriteAttributeStringAsync(null, "version", null, way.Version.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "changeset", null, way.ChangeSet.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "timestamp", null, way.Timestamp.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            await xmlWriter.WriteAttributeStringAsync(null, "user", null, way.User.Name.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "uid", null, way.User.Id.ToString());

            foreach (var nodeIdRef in way.NodeReferenceIds)
            {
                await xmlWriter.WriteStartElementAsync(null, "nd", null);
                await xmlWriter.WriteAttributeStringAsync(null, "ref", null, nodeIdRef.ToString());
                await xmlWriter.WriteEndElementAsync();
            }

            foreach (var tag in way.Tags)
            {
                await WriteTag(tag, xmlWriter);
            }

            await xmlWriter.WriteEndElementAsync();
        }
        
        private static async Task WriteRelation(Relation relation,  XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "relation", null);
            await xmlWriter.WriteAttributeStringAsync(null, "id", null, relation.Id.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "visible", null, relation.Visible.ToString().ToLowerInvariant());
            await xmlWriter.WriteAttributeStringAsync(null, "version", null, relation.Version.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "changeset", null, relation.ChangeSet.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "timestamp", null, relation.Timestamp.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            await xmlWriter.WriteAttributeStringAsync(null, "user", null, relation.User.Name.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "uid", null, relation.User.Id.ToString());

            foreach(var member in relation.Members)
            {
                await WriteRelationMember(member, xmlWriter);
            }

            foreach(var tag in relation.Tags)
            {
                await WriteTag(tag, xmlWriter);
            }

            await xmlWriter.WriteEndElementAsync();
        }
        
        private static async Task WriteTag(KeyValuePair<string, string> tag, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "tag", null);
            await xmlWriter.WriteAttributeStringAsync(null, "k", null, tag.Key);
            await xmlWriter.WriteAttributeStringAsync(null, "v", null, tag.Value);
            await xmlWriter.WriteEndElementAsync();
        }
        private static async Task WriteRelationMember(Member member, XmlWriter xmlWriter)
        {
            await xmlWriter.WriteStartElementAsync(null, "member", null);
            await xmlWriter.WriteAttributeStringAsync(null, "type", null, member.Type.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "ref", null, member.ReferenceId.ToString());
            await xmlWriter.WriteAttributeStringAsync(null, "role", null, member.Role);
            await xmlWriter.WriteEndElementAsync();
        }
    }
}
