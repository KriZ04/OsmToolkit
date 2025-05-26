using Microsoft.Extensions.Logging;

namespace OsmToolkit.Finders.Logging
{
    internal static partial class FinderLogMessages
    {

        //[LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations closest to latitude: {latitude}, longitude: {longitude}.")]
        //internal static partial void LogFindNearest(ILogger logger, int nodeCount, int wayCount, int relationCount, double latitude, double longitude);

        [LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations closest to latitude: {latitude}, longitude: {longitude}.")]
        internal static partial void LogFindNearest(ILogger logger, int nodeCount, int wayCount, int relationCount, double latitude, double longitude);

        [LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations within path distance={distanceMeters} meters.")]
        internal static partial void LogFindNearByPathDistanceResults(ILogger logger, int nodeCount, int wayCount, int relationCount, double distanceMeters);

        [LoggerMessage(LogLevel.Information, Message = "Found {nodeCount} nodes, {wayCount} ways, {relationCount} relations within radius={radiusMeters} meters.")]
        internal static partial void LogFindNearByRadiusResults(ILogger logger, int nodeCount, int wayCount, int relationCount, double radiusMeters);


        [LoggerMessage(LogLevel.Debug, Message = "FindByOsmId({Id}) result: {NodeCount} nodes, {WayCount} ways, {RelationCount} relations.")]
        internal static partial void LogFindByIdResults(ILogger logger, long id, int nodeCount, int wayCount, int relationCount);

        [LoggerMessage(LogLevel.Debug, Message = "FindByTag({Key}, {Value}) result: {NodeCount} nodes, {WayCount} ways, {RelationCount} relations.")]
        internal static partial void LogFindByTagResults(ILogger logger, string key, string value, int nodeCount, int wayCount, int relationCount);

        [LoggerMessage(LogLevel.Debug, Message = "FindByTags([{Tags}]) result: {NodeCount} nodes, {WayCount} ways, {RelationCount} relations.")]
        internal static partial void LogFindByTagsResults(ILogger logger, string tags, int nodeCount, int wayCount, int relationCount);

        [LoggerMessage(LogLevel.Debug, Message = "FindNearestNode({Latitude}, {Longitude}) result: Node {NodeId} at ({NodeLat}, {NodeLon}), distance: {Distance:F2} meters.")]
        internal static partial void LogFindNearestNodeResults(ILogger logger, double latitude, double longitude, long nodeId, double nodeLat, double nodeLon, double distance);

        [LoggerMessage(LogLevel.Debug, Message = "FindNearestNode({Latitude}, {Longitude}) failed: No node found.")]
        internal static partial void LogFindNearestNodeUnable(ILogger logger, double latitude, double longitude);


        [LoggerMessage(LogLevel.Debug, Message = "FindNearbyNodes({Latitude}, {Longitude}), limit={Limit}, tags={TagCount}, allowSameWay={AllowSameWay}, allowSameRelation={AllowSameRelation}")]
        internal static partial void LogFindNearbyNodesStart(ILogger logger, double latitude, double longitude, int limit, int tagCount, bool allowSameWay, bool allowSameRelation);
        [LoggerMessage(LogLevel.Trace, Message = "Filtered by tags: [{Tags}]. Remaining nodes: {RemainingNodeCount}")]
        internal static partial void LogTagFilterResults(ILogger logger, string tags, int remainingNodeCount);

    }
}
