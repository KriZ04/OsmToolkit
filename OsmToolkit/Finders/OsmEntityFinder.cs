using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OsmToolkit.Finders.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OsmToolkit.Finders
{
    /// <summary>
    /// Used for finding specific <see cref="OsmEntity"/> instances in an <see cref="OsmData"/> instance.
    /// </summary>
    internal class OsmEntityFinder : IOsmFinder<OsmEntity>, IOsmFinderExtended<OsmEntity>
    {
        private readonly ILogger<OsmEntityFinder> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="OsmEntityFinder"/> class.
        /// </summary>
        /// <param name="logger">An optional logger diagnostic or debug output. If <c>null</c>, a <see cref="NullLogger{OsmEntityFinder}"/> is used.</param>
        public OsmEntityFinder(ILogger<OsmEntityFinder>? logger = null)
        {
            _logger = logger ?? new NullLogger<OsmEntityFinder>();
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that have a specified id.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that have the specified id.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/> is less than or equal to 0.</exception>
        public OsmData FindByOsmId(OsmData data, long id)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            if (id < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(id), $"Id must be greater than 0.");
            }

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(data.Nodes);
            entities.AddRange(data.Ways);
            entities.AddRange(data.Relations);

            List<Node> foundNodes = new List<Node>();
            List<Way> foundWays = new List<Way>();
            List<Relation> foundRelations = new List<Relation>();

            foreach (OsmEntity entity in entities)
            {
                if (entity.Id == id)
                {
                    if (entity is Node node) foundNodes.Add(node);
                    else if (entity is Way way) foundWays.Add(way);
                    else if (entity is Relation relation) foundRelations.Add(relation);
                }
            }

            return new OsmData(data.Header, data.Bounds, foundNodes, foundWays, foundRelations);
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that contain a specified tag by only key.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that contain the specified tag.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Throws if <paramref name="key"/> is <c>null</c> or an empty string.</exception>
        public OsmData FindByTag(OsmData data, string key)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));
            }

            return FindByTag(data, key, null);
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that contain a specified tag by key and value.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <param name="value">The value describing the corresponding metadata, can be <c>null</c>.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that contain the specified tag and value.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Throws if <paramref name="key"/> is <c>null</c> or an empty string.</exception>
        public OsmData FindByTag(OsmData data, string key, string? value = null)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));
            }

            Dictionary<string, string?> tags = new Dictionary<string, string?>();
            tags.Add(key, value ?? String.Empty);

            OsmData foundData = FindByTags(data, tags);

            FinderLogMessages.LogFindByTagResults(_logger, foundData.Nodes.Count, foundData.Ways.Count, foundData.Relations.Count, key, value ?? "");

            return foundData;
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that contain the specified tags in a dictionary with key-value string pairs.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <see cref="OsmEntity"/> instances.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that contain the specified tags and values.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> or <paramref name="tags"/> is <c>null</c>.</exception>
        public OsmData FindByTags(OsmData data, Dictionary<string, string> tags)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            if (tags == null)
                throw new ArgumentNullException(nameof(tags), "Tags cannot be null, must be defined.");

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(data.Nodes);
            entities.AddRange(data.Ways);
            entities.AddRange(data.Relations);

            List<Node> foundNodes = new List<Node>();
            List<Way> foundWays = new List<Way>();
            List<Relation> foundRelations = new List<Relation>();

            foreach (OsmEntity entity in entities)
            {
                bool isNotFound = false;
                foreach (string key in tags.Keys)
                {
                    if (!entity.Tags.ContainsKey(key) || (tags[key] != String.Empty && entity.Tags[key] != tags[key]))
                    {
                        isNotFound = true;
                        break;
                    }
                }

                if (!isNotFound)
                {
                    if (entity is Node node) foundNodes.Add(node);
                    else if (entity is Way way) foundWays.Add(way);
                    else if (entity is Relation relation) foundRelations.Add(relation);
                }
            }

            return new OsmData(data.Header, data.Bounds, foundNodes, foundWays, foundRelations);
        }

        /// <summary>
        /// Finds the nearest possible <see cref="Node"/> instance from a specified coordinate.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <returns>An <see cref="OsmData"/> instance with the nearest possible <see cref="Node"/> instance.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        public OsmData FindNearest(OsmData data, double latitude, double longitude)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            List<Node> foundNodes = new List<Node>();

            foreach (Node node in data.Nodes)
            {
                if (foundNodes.Count == 0)
                    foundNodes.Add(node);
                else if (CoordinatesDistanceMeters(latitude, longitude, node.Latitude, node.Longitude) < CoordinatesDistanceMeters(latitude, longitude, foundNodes[0].Latitude, foundNodes[0].Longitude))
                    foundNodes[0] = node;
            }

            FinderLogMessages.LogFindNearest(_logger, foundNodes.Count, 0, 0, latitude, longitude);

            return new OsmData(data.Header, data.Bounds, foundNodes, new List<Way>(), new List<Relation>());
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances from a specified coordinate that are within a specified path distance.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="distanceMeters">Distance in meters for <see cref="OsmEntityFinder"/> to search within.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that are within path distance.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        public OsmData FindNearByPathDistance(OsmData data, double latitude, double longitude, double distanceMeters)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            if (data.Nodes.Count == 0)
            {
                FinderLogMessages.LogFindNearByPathDistanceResults(_logger, 0, 0, 0, distanceMeters);
                return new OsmData(data.Header, data.Bounds);
            }

            var nodeDict = data.Nodes.ToDictionary(node => node.Id);

            var graph = new Dictionary<long, List<(long neighborId, double edgeLength)>>();
            foreach (var way in data.Ways)
            {
                for (int i = 0; i < way.NodeReferenceIds.Count - 1; i++)
                {
                    var fromNodeId = way.NodeReferenceIds[i];
                    var toNodeId = way.NodeReferenceIds[i + 1];
                    if (nodeDict.TryGetValue(fromNodeId, out Node? fromNode) && nodeDict.TryGetValue(toNodeId, out Node? toNode))
                    {
                        double distance = CoordinatesDistanceMeters(fromNode.Latitude, fromNode.Longitude, toNode.Latitude, toNode.Longitude);

                        if (!graph.ContainsKey(fromNodeId))
                            graph[fromNodeId] = new List<(long, double)>();
                        if (!graph.ContainsKey(toNodeId))
                            graph[toNodeId] = new List<(long, double)>();

                        graph[fromNodeId].Add((toNodeId, distance));
                        graph[toNodeId].Add((fromNodeId, distance));
                    }
                }
            }

            Node startNode = data.Nodes.OrderBy(node => CoordinatesDistanceMeters(latitude, longitude, node.Latitude, node.Longitude)).First();

            // Dijkstra
            var visited = new HashSet<long>();
            var queue = new Queue<(long nodeId, double pathDistance)>();
            var resultNodes = new HashSet<Node>();

            queue.Enqueue((startNode.Id, 0));
            visited.Add(startNode.Id);

            while (queue.Count > 0)
            {
                var (currentId, currentDistance) = queue.Dequeue();
                resultNodes.Add(nodeDict[currentId]);

                if (!graph.ContainsKey(currentId))
                    continue;

                foreach (var (neighborId, edgeDistance) in graph[currentId])
                {
                    double newDistance = currentDistance + edgeDistance;
                    if (newDistance <= distanceMeters && !visited.Contains(neighborId))
                    {
                        visited.Add(neighborId);
                        queue.Enqueue((neighborId, newDistance));
                    }
                }
            }

            var nodeIdsInRange = new HashSet<long>(resultNodes.Select(node => node.Id));
            var waysInRange = data.Ways.Where(way => way.NodeReferenceIds.Any(id => nodeIdsInRange.Contains(id)));
            var relationsInRange = data.Relations.Where(relation => relation.Members.Any(member => nodeIdsInRange.Contains(member.ReferenceId)));

            var results = new OsmData(data.Header, data.Bounds, resultNodes, waysInRange, relationsInRange);
            FinderLogMessages.LogFindNearByPathDistanceResults(_logger, results.Nodes.Count, results.Ways.Count, results.Relations.Count, distanceMeters);

            return results;
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances from a specified coordinate that are within a specified radius.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="radiusMeters">Radius in meters for <see cref="OsmEntityFinder"/> to search within.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that are within radius.</returns>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        public OsmData FindNearByRadius(OsmData data, double latitude, double longitude, double radiusMeters)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            HashSet<Node> resultNodes = new HashSet<Node>();

            foreach (Node node in data.Nodes)
            {
                if (CoordinatesDistanceMeters(latitude, longitude, node.Latitude, node.Longitude) <= radiusMeters)
                    resultNodes.Add(node);
            }

            var nodeIdsInRange = new HashSet<long>(resultNodes.Select(node => node.Id));
            var waysInRange = data.Ways.Where(way => way.NodeReferenceIds.Any(id => nodeIdsInRange.Contains(id)));
            var relationsInRange = data.Relations.Where(relation => relation.Members.Any(member => nodeIdsInRange.Contains(member.ReferenceId)));

            var results = new OsmData(data.Header, data.Bounds, resultNodes, waysInRange, relationsInRange);
            FinderLogMessages.LogFindNearByRadiusResults(_logger, results.Nodes.Count, results.Ways.Count, results.Relations.Count, radiusMeters);

            return new OsmData(data.Header, data.Bounds, resultNodes, waysInRange, relationsInRange);
        }

        private static double CoordinatesDistanceMeters(double latitude1, double longitude1, double latitude2, double longitude2)
        {
            const double EARTH_RADIUS = 6371000;

            // Degrees to radians
            double latitudeRadians1 = latitude1 * Math.PI / 180;
            double latitudeRadians2 = latitude2 * Math.PI / 180;
            double latitudeDifference = (latitude2 - latitude1) * Math.PI / 180;
            double longitudeDifference = (longitude2 - longitude1) * Math.PI / 180;

            // Haversine formula
            double a = Math.Sin(latitudeDifference / 2) * Math.Sin(latitudeDifference / 2) +
                       Math.Cos(latitudeRadians1) * Math.Cos(latitudeRadians2) *
                       Math.Sin(longitudeDifference / 2) * Math.Sin(longitudeDifference / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            double distance = EARTH_RADIUS * c;
            return distance;
        }
    }
}
