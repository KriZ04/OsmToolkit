using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OsmToolkit.Models;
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
    internal class OsmEntityFinder : IOsmFinder<OsmEntity>
    {
        private readonly ILogger<OsmEntityFinder> _logger;
        /// <summary>
        /// <see cref="OsmData"/> for <see cref="OsmEntityFinder"/> to use and search through.
        /// </summary>
        public OsmData Data { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OsmEntityFinder"/> class.
        /// </summary>
        /// <param name="data">Data for <see cref="OsmEntityFinder"/> to use and search through.</param>
        /// <param name="logger">An optional logger diagnostic or debug output. If <c>null</c>, a <see cref="NullLogger{OsmEntityFinder}"/> is used.</param>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="data"/> is <c>null</c>.</exception>
        public OsmEntityFinder(OsmData data, ILogger<OsmEntityFinder>? logger = null) 
        {
            if (data == null) 
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            Data = data;
            _logger = logger ?? new NullLogger<OsmEntityFinder>();
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that contain a specified tag by only key.
        /// </summary>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <returns>A <see cref="OsmData"/> with <see cref="OsmEntity"/> instances that contain the specified tag.</returns>
        /// <exception cref="ArgumentException">Throws if <paramref name="key"/> is <c>null</c> or an empty string.</exception>
        public OsmData FindByTag(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));

            return FindByTag(key, null);
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that contain a specified tag by key and value.
        /// </summary>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <param name="value">The value describing the corresponding metadata, can be <c>null</c>.</param>
        /// <returns>A <see cref="OsmData"/> with <see cref="OsmEntity"/> instances that contain the specified tag and value.</returns>
        /// <exception cref="ArgumentException">Throws if <paramref name="key"/> is <c>null</c> or an empty string.</exception>
        public OsmData FindByTag(string key, string? value = null)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(Data.Nodes);
            entities.AddRange(Data.Ways);
            entities.AddRange(Data.Relations);

            List<Node> foundNodes = new List<Node>();
            List<Way> foundWays = new List<Way>();
            List<Relation> foundRelations = new List<Relation>();

            foreach (OsmEntity entity in entities)
            {
                if (entity.Tags.ContainsKey(key) && (value == null || entity.Tags[key] == value))
                {
                    if (entity is Node node) foundNodes.Add(node);
                    else if (entity is Way way) foundWays.Add(way);
                    else if (entity is Relation relation) foundRelations.Add(relation);
                }
                    
            }

            return new OsmData(Data.Header, Data.Bounds, foundNodes, foundWays, foundRelations);
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances from a specified coordinate that are within a specified path distance.
        /// </summary>
        /// <param name="lat">Latitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="lon">Longitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="distanceMeters">Distance in meters for <see cref="OsmEntityFinder"/> to search within.</param>
        /// <returns>A <see cref="OsmData"/> with <see cref="OsmEntity"/> instances that are within path distance.</returns>
        public OsmData FindNearByPathDistance(double lat, double lon, double distanceMeters)
        {
            var nodeDict = Data.Nodes.ToDictionary(node => node.Id);
            
            var graph = new Dictionary<long, List<(long neighborId, double edgeLength)>>();
            foreach (var way in Data.Ways)
            {
                for (int i = 0; i < way.NodeReferenceIds.Count - 1; i++)
                {
                    var fromId = way.NodeReferenceIds[i];
                    var toId = way.NodeReferenceIds[i + 1];
                    if (nodeDict.TryGetValue(fromId, out Node? fromNode) && nodeDict.TryGetValue(toId, out Node? toNode))
                    {
                        double distance = HaversineDistanceMeters(fromNode.Latitude, fromNode.Longitude, toNode.Latitude, toNode.Longitude);

                        if (!graph.ContainsKey(fromId))
                            graph[fromId] = new List<(long, double)>();
                        if (!graph.ContainsKey(toId))
                            graph[toId] = new List<(long, double)>();

                        graph[fromId].Add((toId, distance));
                        graph[toId].Add((fromId, distance));
                    }
                }
            }

            
            Node startNode = Data.Nodes.OrderBy(node => HaversineDistanceMeters(lat, lon, node.Latitude, node.Longitude)).First();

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
            var waysInRange = Data.Ways.Where(way => way.NodeReferenceIds.Any(id => nodeIdsInRange.Contains(id)));
            var relationsInRange = Data.Relations.Where(relation => relation.Members.Any(member => nodeIdsInRange.Contains(member.ReferenceId)));

            return new OsmData(Data.Header, Data.Bounds, resultNodes, waysInRange, relationsInRange);
        }

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances from a specified coordinate that are within a specified radius.
        /// </summary>
        /// <param name="lat">Latitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="lon">Longitude for <see cref="OsmEntityFinder"/> to search from.</param>
        /// <param name="radiusMeters">Radius in meters for <see cref="OsmEntityFinder"/> to search within.</param>
        /// <returns>A <see cref="OsmData"/> with <see cref="OsmEntity"/> instances that are within radius.</returns>
        public OsmData FindNearByRadius(double lat, double lon, double radiusMeters)
        {
            HashSet<Node> resultNodes = new HashSet<Node>();

            foreach (Node node in Data.Nodes)
            {
                if (HaversineDistanceMeters(lat, lon, node.Latitude, node.Longitude) <= radiusMeters)
                    resultNodes.Add(node);
            }

            var nodeIdsInRange = new HashSet<long>(resultNodes.Select(node => node.Id));
            var waysInRange = Data.Ways.Where(way => way.NodeReferenceIds.Any(id => nodeIdsInRange.Contains(id)));
            var relationsInRange = Data.Relations.Where(relation => relation.Members.Any(member => nodeIdsInRange.Contains(member.ReferenceId)));

            return new OsmData(Data.Header, Data.Bounds, resultNodes, waysInRange, relationsInRange);
        }

        private static double HaversineDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double EARTH_RADIUS = 6371000;

            // Degrees to radians
            double latRadians1 = lat1 * Math.PI / 180;
            double latRadians2 = lat2 * Math.PI / 180;
            double latDifference = (lat2 - lat1) * Math.PI / 180;
            double lonDifference = (lon2 - lon1) * Math.PI / 180;

            // Haversine formula
            double a = Math.Sin(latDifference / 2) * Math.Sin(latDifference / 2) +
                       Math.Cos(latRadians1) * Math.Cos(latRadians2) *
                       Math.Sin(lonDifference / 2) * Math.Sin(lonDifference / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            double distance = EARTH_RADIUS * c;
            return distance;
        }
    }
}
