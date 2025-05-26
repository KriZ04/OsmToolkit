namespace OsmToolkit.Finders
{
    /// <summary>
    /// Defines finder methods for finding specific <typeparamref name="T"/> instances in an <see cref="OsmData"/> instance.
    /// This interface replaces <see cref="IOsmFinder{T}"/> and provides additional features.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="OsmEntity"/> instances to find.</typeparam>
    public interface IOsmFinderV2<T> where T : OsmEntity
    {
        /// <summary>
        /// Finds <typeparamref name="T"/> instances that have a specified id.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="id">Unique identifier for <typeparamref name="T"/>, must be of values above 0.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that have the specified id.</returns>
        OsmData FindByOsmId(OsmData data, long id);

        /// <summary>
        /// Finds <typeparamref name="T"/> instances that contain a specified tag by only key.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that contain the specified tag.</returns>
        OsmData FindByTag(OsmData data, string key);

        /// <summary>
        /// Finds <typeparamref name="T"/> instances that contain a specified tag by key and value.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <param name="value">The value describing the corresponding metadata, can be <c>null</c>.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that contain the specified tag and value.</returns>
        OsmData FindByTag(OsmData data, string key, string? value = null);

        /// <summary>
        /// Finds <typeparamref name="T"/> instances that contain the specified tags in a dictionary with key-value string pairs.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <typeparamref name="T"/> instances.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that contain the specified tags and values.</returns>
        OsmData FindByTags(OsmData data, Dictionary<string, string> tags);


        /// <summary>
        /// Finds the nearest possible <see cref="Node"/> instance from a specified <see cref="Node"/>'s coordinate.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="node">Node for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <returns>Nearest possible <see cref="Node"/> instance, otherwise; <c>null</c>.</returns>
        Node? FindNearestNode(OsmData data, Node node);

        /// <summary>
        /// Finds the nearest possible <see cref="Node"/> instance from a specified <see cref="Node"/>'s coordinate with a tags filter.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="node">Node for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <typeparamref name="T"/> instances.</param>
        /// <returns>Nearest possible <see cref="Node"/> instance, otherwise; <c>null</c>.</returns>
        Node? FindNearestNode(OsmData data, Node node, Dictionary<string, string> tags);

        /// <summary>
        /// Finds the nearest possible <see cref="Node"/> instance from a specified coordinate.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <returns>Nearest possible <see cref="Node"/> instance, otherwise; <c>null</c>.</returns>
        Node? FindNearestNode(OsmData data, double latitude, double longitude);

        /// <summary>
        /// Finds the nearest possible <see cref="Node"/> instance from a specified coordinate with a tags filter.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <typeparamref name="T"/> instances.</param>
        /// <returns>Nearest possible <see cref="Node"/> instance, otherwise; <c>null</c>.</returns>
        Node? FindNearestNode(OsmData data, double latitude, double longitude, Dictionary<string, string> tags);


        /// <summary>
        /// Finds a limited amount of nearby <see cref="T"/> instances from a specified <see cref="Node"/>'s coordinate. Allows nodes from the same <see cref="Way"/> and <see cref="Relation"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="node">Node for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="limit">Max limit of nearby <see cref="T"/> instances to find.</param>
        /// <returns>An <see cref="IReadOnlyList{Node}"/> instance with a limited amount of <see cref="Node"/> instances.</returns>
        IReadOnlyList<Node> FindNearbyNodes(OsmData data, Node node, int limit);

        /// <summary>
        /// Finds a limited amount of nearby <see cref="T"/> instances from a specified <see cref="Node"/>'s coordinate with optional tags and rules for allowing nodes from the <see cref="Way"/> and <see cref="Relation"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="node">Node for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="limit">Max limit of nearby <see cref="T"/> instances to find.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <see cref="T"/> instances.</param>
        /// <param name="allowSameWay">Whether multiple <see cref="T"/> instances within the same <see cref="Way"/> can be included in the results.</param>
        /// <param name="allowSameRelation">Whether multiple <see cref="T"/> instances within the same <see cref="Relation"/> can be included in the results.</param>
        /// <returns>An <see cref="IReadOnlyList{Node}"/> instance with a limited amount of <see cref="Node"/> instances.</returns>
        IReadOnlyList<Node> FindNearbyNodes(OsmData data, Node node, int limit, Dictionary<string, string>? tags = null, bool allowSameWay = true, bool allowSameRelation = true);

        /// <summary>
        /// Finds a limited amount of nearby <see cref="T"/> instances from a specified coordinate. Allows nodes from the same <see cref="Way"/> and <see cref="Relation"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="limit">>Max limit of nearby <see cref="T"/> instances to find.</param>
        /// <returns>An <see cref="IReadOnlyList{Node}"/> instance with a limited amount of <see cref="Node"/> instances.</returns>
        IReadOnlyList<Node> FindNearbyNodes(OsmData data, double latitude, double longitude, int limit);
        
        /// <summary>
        /// Finds a limited amount of nearby <see cref="T"/> instances from a specified coordinate with optional tags and rules for allowing nodes from the <see cref="Way"/> and <see cref="Relation"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="limit">>Max limit of nearby <see cref="T"/> instances to find.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <see cref="T"/> instances.</param>
        /// <param name="allowSameWay">Whether multiple <see cref="T"/> instances within the same <see cref="Way"/> can be included in the results.</param>
        /// <param name="allowSameRelation">Whether multiple <see cref="T"/> instances within the same <see cref="Relation"/> can be included in the results.</param>
        /// <returns>An <see cref="IReadOnlyList{Node}"/> instance with a limited amount of <see cref="Node"/> instances.</returns>
        IReadOnlyList<Node> FindNearbyNodes(OsmData data, double latitude, double longitude, int limit, Dictionary<string, string>? tags = null, bool allowSameWay = true, bool allowSameRelation = true);


        /// <summary>
        /// Finds <typeparamref name="T"/> instances from a specified <see cref="Node"/>'s that are within a specified radius.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="node">Node for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="radiusMeters">Radius in meters for <see cref="IOsmFinderV2{T}"/> to search within.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that are within radius.</returns>
        OsmData FindNearByRadius(OsmData data, Node node, double radiusMeters);

        /// <summary>
        /// Finds <typeparamref name="T"/> instances from a specified coordinate that are within a specified radius.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="lat">Latitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="lon">Longitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="radiusMeters">Radius in meters for <see cref="IOsmFinderV2{T}"/> to search within.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that are within radius.</returns>
        OsmData FindNearByRadius(OsmData data, double lat, double lon, double radiusMeters);

        /// <summary>
        /// Finds <typeparamref name="T"/> instances from a specified <see cref="Node"/>'s coordinate that are within a specified path distance.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="node">Node for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="distanceMeters">Distance in meters for <see cref="IOsmFinderV2{T}"/> to search within.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that are within path distance.</returns>
        OsmData FindNearByPathDistance(OsmData data, Node node, double distanceMeters);

        /// <summary>
        /// Finds <typeparamref name="T"/> instances from a specified coordinate that are within a specified path distance.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="lat">Latitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="lon">Longitude for <see cref="IOsmFinderV2{T}"/> to search from.</param>
        /// <param name="distanceMeters">Distance in meters for <see cref="IOsmFinderV2{T}"/> to search within.</param>
        /// <returns>An <see cref="OsmData"/> instance with <typeparamref name="T"/> instances that are within path distance.</returns>
        OsmData FindNearByPathDistance(OsmData data, double lat, double lon, double distanceMeters);


        /// <summary>
        /// Finds the shortest possible path made up of <see cref="T"/> instances from a specified <c>start</c> <see cref="Node"/>'s coordinate to a specified <c>target</c> <see cref="Node"/>'s coordinate with <c>default</c> <see cref="PathOptions"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="startNode">Node for <see cref="IOsmFinderV2{T}"/> to start searching from.</param>
        /// <param name="targetNode">Node for <see cref="IOsmFinderV2{T}"/> to try to reach.</param>
        /// <returns>An <see cref="OsmPath"/> instance with an <see cref="OsmData"/> instance containing the <see cref="OsmEntity"/> instances that make up the shortest valid path, the total distance in meters and <c>startnode</c> and <c>endnode</c> of the path.
        /// If no valid path was found, an empty <see cref="OsmPath"/> instance is returned with a description describing that it could not find a valid path.</returns>
        OsmPath FindShortestPath(OsmData data, Node startNode, Node targetNode);

        /// <summary>
        /// Finds the shortest possible path made up of <see cref="T"/> instances from a specified <c>start</c> <see cref="Node"/>'s coordinate to a specified <c>target</c> <see cref="Node"/>'s coordinate with <c>custom</c> <see cref="PathOptions"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="startNode">Node for <see cref="IOsmFinderV2{T}"/> to start searching from.</param>
        /// <param name="targetNode">Node for <see cref="IOsmFinderV2{T}"/> to try to reach.</param>
        /// <param name="pathOptions">Options defining which <see cref="Way"/> instances <see cref="IOsmFinderV2{T}"/> can search through.</param>
        /// <returns>An <see cref="OsmPath"/> instance with an <see cref="OsmData"/> instance containing the <see cref="OsmEntity"/> instances that make up the shortest valid path, the total distance in meters and <c>startnode</c> and <c>endnode</c> of the path.
        /// If no valid path was found, an empty <see cref="OsmPath"/> instance is returned with a description describing that it could not find a valid path.</returns>
        OsmPath FindShortestPath(OsmData data, Node startNode, Node targetNode, PathOptions pathOptions);

        /// <summary>
        /// Finds the shortest possible path made up of <see cref="T"/> instances from a specified <c>start</c> coordinate to a specified <c>target</c> coordinate with <c>default</c> <see cref="PathOptions"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="startLatitude">Latitude for <see cref="IOsmFinderV2{T}"/> to start searching from.</param>
        /// <param name="startLongitude">Longitude for <see cref="IOsmFinderV2{T}"/> to start searching from.</param>
        /// <param name="targetLatitude">Latitude for <see cref="IOsmFinderV2{T}"/> to try to reach.</param>
        /// <param name="targetLongitude">Longitude for <see cref="IOsmFinderV2{T}"/> to try to reach.</param>
        /// <returns>An <see cref="OsmPath"/> instance with an <see cref="OsmData"/> instance containing the <see cref="OsmEntity"/> instances that make up the shortest valid path, the total distance in meters and <c>startnode</c> and <c>endnode</c> of the path.
        /// If no valid path was found, an empty <see cref="OsmPath"/> instance is returned with a description describing that it could not find a valid path.</returns>
        OsmPath FindShortestPath(OsmData data, double startLatitude, double startLongitude, double targetLatitude, double targetLongitude);

        /// <summary>
        /// Finds the shortest possible path made up of <see cref="T"/> instances from a specified <c>start</c> coordinate to a specified <c>target</c> coordinate with <c>custom</c> <see cref="PathOptions"/>.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderV2{T}"/> to use and search through.</param>
        /// <param name="startLatitude">Latitude for <see cref="IOsmFinderV2{T}"/> to start searching from.</param>
        /// <param name="startLongitude">Longitude for <see cref="IOsmFinderV2{T}"/> to start searching from.</param>
        /// <param name="targetLatitude">Latitude for <see cref="IOsmFinderV2{T}"/> to try to reach.</param>
        /// <param name="targetLongitude">Longitude for <see cref="IOsmFinderV2{T}"/> to try to reach.</param>
        /// <param name="pathOptions">Options defining which <see cref="Way"/> instances <see cref="T"/> can search through.</param>
        /// <returns>An <see cref="OsmPath"/> instance with an <see cref="OsmData"/> instance containing the <see cref="OsmEntity"/> instances that make up the shortest valid path, the total distance in meters and <c>startnode</c> and <c>endnode</c> of the path.
        /// If no valid path was found, an empty <see cref="OsmPath"/> instance is returned with a description describing that it could not find a valid path.</returns>
        OsmPath FindShortestPath(OsmData data, double startLatitude, double startLongitude, double targetLatitude, double targetLongitude, PathOptions pathOptions);
    }
}
