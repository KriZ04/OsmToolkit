using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Finders.Logging
{
    internal static partial class FinderLogMessages
    {
        [LoggerMessage(LogLevel.Error, Message = "{key} cannot be null or empty string.")]
        internal static partial void LogKeyNullOrEmptyError(ILogger logger, string key);

        [LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations matching tag key='{key}' and value='{value}'.")]
        internal static partial void LogFindByTagResults(ILogger logger, int nodeCount, int wayCount, int relationCount, string key, string value);

        [LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations within path distance='{distanceMeters}' meters.")]
        internal static partial void LogFindNearByPathDistanceResults(ILogger logger, int nodeCount, int wayCount, int relationCount, double distanceMeters);

        [LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations within radius='{radiusMeters}' meters.")]
        internal static partial void LogFindNearByRadiusResults(ILogger logger, int nodeCount, int wayCount, int relationCount, double radiusMeters);
    }
}
