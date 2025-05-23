using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization.Json.Logging
{
    internal static partial class SerializationJsonLogMessage
    {
        [LoggerMessage(LogLevel.Information, Message = "OSM data was successfully serialized to string.")]
        internal static partial void LogSerializeAsync(ILogger logger);

        [LoggerMessage(LogLevel.Information, Message = "Saved OSM data successfully in {path}.")]
        internal static partial void LogSerializeToFileAsync(ILogger logger, string path);

        [LoggerMessage(LogLevel.Information, Message = "Saved OSM data successfully to your stream.")]
        internal static partial void LogSerializeToStreamAsync(ILogger logger);
    }
}
