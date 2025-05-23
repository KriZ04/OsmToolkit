using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OsmToolkit.Models.Dto;
using OsmToolkit.Serialization.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization.Json
{
    /// <summary>
    /// Provides functionality for deserializing OSM Json data into <see cref="OsmData"/> objects.
    /// </summary>
    internal class OsmJsonDeserializer : IOsmJsonDeserializer
    {
        private readonly ILogger<OsmJsonDeserializer> _logger;
        private readonly IFileProvider _fileProvider;
        /// <summary>
        /// Initializes a new instance of <see cref="OsmJsonDeserializer"/> class with optional logging and file access support.
        /// </summary>
        /// <param name="logger">An optional logger for diagnostics. If not provided, a <see cref="Microsoft.Extensions.Logging.Abstractions.NullLogger{OsmJsonDeserializer}"/> is used.</param>
        /// <param name="fileProvider">An optional file provider used to open input streams. If not provided, a default <see cref="FileProvider"/> implementation is used.</param>
        public OsmJsonDeserializer(ILogger<OsmJsonDeserializer>? logger = null, IFileProvider? fileProvider = null)
        {
            _logger = logger ?? new NullLogger<OsmJsonDeserializer>();
            _fileProvider = fileProvider ?? new FileProvider();
        }
        /// <inheritdoc />
        public async Task<OsmData> DeserializeAsync(string input, CancellationToken cancellationToken = default)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            using var stream = new MemoryStream(bytes);
            return await DeserializeWithReaderAsync(stream, cancellationToken);
        }
        /// <inheritdoc />
        public async Task<OsmData> DeserializeFromFileAsync(string path, CancellationToken cancellationToken = default)
        {
            var fileExtension = path.Split('.').Last();

            if (fileExtension != "osm" && fileExtension != "json")
            {
                throw new ArgumentException($"{fileExtension} is invalid file format, must be 'osm' or 'json'.", nameof(fileExtension));
            }

            await using var stream = await _fileProvider.OpenReadAsync(path, cancellationToken);
            return await DeserializeWithReaderAsync(stream, cancellationToken);
        }
        /// <inheritdoc />
        public async Task<OsmData> DeserializeFromStreamAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            return await DeserializeWithReaderAsync(stream, cancellationToken);
        }

        private async Task<OsmData> DeserializeWithReaderAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var dto = await JsonSerializer.DeserializeAsync<OsmDataDto>(stream, options, cancellationToken)
                ?? throw new InvalidDataException("Failed to deserialize JSON darta.");

            // Converting dto to their classes.
            var header = ParseHeader(dto);
            var bounds = ParseBounds(dto);
            var nodes = ParseNodes(dto);
            var ways = ParseWays(dto);
            var relations = ParseRelation(dto);

            return new OsmData(header, bounds, nodes, ways, relations);
        }

        private OsmHeader ParseHeader(OsmDataDto dto)
        {
            return new OsmHeader(
                dto.Header.Version,
                dto.Header.Generator,
                dto.Header.Copyright,
                dto.Header.Attribution,
                dto.Header.License);
        }

        private OsmCoordinateBounds ParseBounds(OsmDataDto dto)
        {
            return new OsmCoordinateBounds(
                dto.Bounds.Minlat,
                dto.Bounds.Minlon,
                dto.Bounds.Maxlat,
                dto.Bounds.Maxlon);
        }

        private IEnumerable<Node> ParseNodes(OsmDataDto dto)
        {
            if (dto.Nodes == null)
            {
                return Enumerable.Empty<Node>();
            }
            return dto.Nodes.Select(n =>
            {
                if (n.User is null)
                {
                    throw new ArgumentNullException(nameof(n.User), "User cannot be null.");
                }

                return new Node(
                    n.Id,
                    n.Visible,
                    n.Version,
                    n.ChangeSet,
                    n.Timestamp,
                    ParseUser(n.User),
                    n.Lat,
                    n.Lon,
                    n.Tags);
            });
        }

        private IEnumerable<Way> ParseWays(OsmDataDto dto)
        {
            if (dto.Ways == null) 
            {
                return Enumerable.Empty<Way>();
                //return null;
            }
            return dto.Ways.Select(w =>
            {
                if (w.User is null)
                {
                    throw new ArgumentNullException(nameof(w.User), "User cannot be null.");
                }

                return new Way(
                    w.Id,
                    w.Visible,
                    w.Version,
                    w.ChangeSet,
                    w.Timestamp,
                    ParseUser(w.User),
                    w.NodeRefs,
                    w.Tags);
            });
        }

        private IEnumerable<Relation> ParseRelation(OsmDataDto dto)
        {
            if (dto.Relations == null)
            {
                return Enumerable.Empty<Relation>();
            }
            return dto.Relations.Select(r =>
            {
                if (r.User is null)
                {
                    throw new ArgumentNullException(nameof(r.User), "User cannot be null.");
                }
                if (r.Members is null)
                {
                    throw new ArgumentNullException(nameof(r.Members), $"Members cannot be null.");
                }

                return new Relation(
                 r.Id,
                 r.Visible,
                 r.Version,
                 r.ChangeSet,
                 r.Timestamp,
                 ParseUser(r.User),
                 ParseMembers(r.Members).ToList(),
                 r.Tags);
            });
        }

        private IEnumerable<Member> ParseMembers(List<MemberDto> membersDto)
        {
            if (membersDto is null)
            {
                throw new ArgumentNullException(nameof(membersDto), $"Members cannot be null.");
            }
            if (membersDto.Count < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(membersDto), $"Members must have at least one element.");
            }
            return membersDto.Select(m => new Member(m.Type, m.Ref, m.Role));
        }

        private User ParseUser(UserDto userDto)
        {
            if (userDto is null)
                throw new ArgumentNullException(nameof(userDto), "User cannot be null.");

            if (string.IsNullOrWhiteSpace(userDto.Name))
                throw new ArgumentException("User name cannot be null or empty.", nameof(userDto.Name));

            return new User(userDto.Id, userDto.Name);
        }
    }
}
