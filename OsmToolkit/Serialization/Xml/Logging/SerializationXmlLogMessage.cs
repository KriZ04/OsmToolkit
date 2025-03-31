using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization.Xml.Logging
{
    internal static partial class SerializationXmlLogMessage
    {
        [LoggerMessage(LogLevel.Information, Message = "{stringWriter} was successfully serialized to string.")]
        internal static partial void LogSerializeAsync(ILogger logger, StringWriter stringWriter);

        [LoggerMessage(LogLevel.Information, Message = "Saved OSM data successfully in {path}.")]
        internal static partial void LogSerializeToFileAsync(ILogger logger, string path);

        [LoggerMessage(LogLevel.Information, Message = "Saved OSM data successfully to your stream.")]
        internal static partial void LogSerializeToStreamAsync(ILogger logger);

        internal static void LogWritingEntityStarted(ILogger logger, ReferenceType type, long id)
        {
            LogWritingEntityStartedGenerated(logger, type.ToString(), id);
        }
        internal static void LogWritingEntityFinished(ILogger logger, ReferenceType type, long id)
        {
            LogWritingEntityFinishedGenerated(logger, type.ToString(), id);
        }

        [LoggerMessage(LogLevel.Trace, Message = "Started writing {entity} with ID: '{id}'")]
        private static partial void LogWritingEntityStartedGenerated(ILogger logger, string entity, long id);
        [LoggerMessage(LogLevel.Trace, Message = "Successfully written {entity} with ID: '{id}'")]
        private static partial void LogWritingEntityFinishedGenerated(ILogger logger, string entity, long id);
    }
}
