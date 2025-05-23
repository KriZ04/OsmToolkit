using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OsmToolkit.Serialization.Json.Logging;
using OsmToolkit.Serialization.Xml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization.Json
{
    /// <summary>
    /// Provides functionality for serializing <see cref="OsmData"/> objects to OSM-compatible JSON format.
    /// </summary>
    public class OsmJsonSerializer : IOsmJsonSerializer
    {
        private readonly ILogger<OsmJsonSerializer> _logger;
        /// <summary>
        /// Initializes a new instance of the <see cref="OsmJsonSerializer"/> class with optional logging.
        /// </summary>
        /// <param name="logger">n optional logger for diagnostic or debug output. If null, a <see cref="NullLogger{T}"/> is used.</param>
        public OsmJsonSerializer(ILogger<OsmJsonSerializer>? logger = null)
        {
            _logger = logger ?? new NullLogger<OsmJsonSerializer>(); ;
        }
        /// <inheritdoc />
        public Task<string> SerializeAsync(OsmData data, CancellationToken cancellationToken = default)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
                };

                data.SortOsmData();

                string jsonString = JsonSerializer.Serialize(data, options);

                SerializationJsonLogMessage.LogSerializeAsync(_logger);
                return Task.FromResult(jsonString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to serialize OSM data to JSON.");
                throw;
            }
        }
        /// <inheritdoc />
        public async Task SerializeToFileAsync(OsmData data, string path, CancellationToken cancellationToken = default)
        {
            try
            {
                data.SortOsmData();

                await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
                await SerializeToStreamAsync(data, stream, cancellationToken);
                SerializationJsonLogMessage.LogSerializeToFileAsync(_logger, path);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to serialize OSM data to file: {path}", ex);
                throw;
            }
        }
        /// <inheritdoc />
        public async Task SerializeToStreamAsync(OsmData data, Stream stream, CancellationToken cancellationToken = default)
        {
            try
            {
                data.SortOsmData();

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                await JsonSerializer.SerializeAsync(stream, data, options, cancellationToken);
                SerializationJsonLogMessage.LogSerializeToStreamAsync(_logger);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to serialize OSM data to stream.");
                throw;
            }
        }
    }
}
