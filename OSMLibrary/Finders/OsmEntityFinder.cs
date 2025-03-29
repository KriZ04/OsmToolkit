using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OsmToolkit.Finders
{
    public class OsmEntityFinder : IOsmFinder<OsmEntity>
    {
        public OsmData Data { get; set; }
        public OsmEntityFinder(OsmData data) 
        {
            if (data == null) 
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            Data = data;
        }
        public IEnumerable<OsmEntity> FindByTag(string key)
        {
            if (!string.IsNullOrEmpty(key))
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));

            return FindByTag(key, null);
        }

        public IEnumerable<OsmEntity> FindByTag(string key, string? value = null)
        {
            if (!string.IsNullOrEmpty(key))
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(Data.Nodes);
            entities.AddRange(Data.Ways);
            entities.AddRange(Data.Relations);

            List<OsmEntity> foundEntities = new List<OsmEntity>();

            foreach (OsmEntity entity in entities)
            {
                if (entity.Tags.ContainsKey(key) && (value == null || entity.Tags[key] == value))
                    foundEntities.Add(entity);
            }

            return foundEntities;
        }

        public IEnumerable<OsmEntity> FindNearByPathDistance(double lat, double lon, double distanceMeters)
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
            var resultNodes = new List<Node>();

            queue.Enqueue((startNode.Id, 0));
            visited.Add(startNode.Id);

            while (queue.Count > 0)
            {
                var (currentId, currentDistance) = queue.Dequeue();
                resultNodes.Add(nodeDict[currentId]);

                if (!graph.ContainsKey(currentId)) continue;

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
            var relationsInRange = Data.Relations.Where(relation => relation.Members.Any(member => nodeIdsInRange.Contains(member.ReferenceId))); // depends on your relation structure

            return resultNodes.Cast<OsmEntity>().Concat(waysInRange).Concat(relationsInRange);
        }

        public IEnumerable<OsmEntity> FindNearByRadius(double lat, double lon, double radiusMeters)
        {
            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(Data.Nodes);

            List<OsmEntity> foundEntities = new List<OsmEntity>();

            foreach (OsmEntity entity in entities)
            {
                if (entity is Node node)
                {
                    if (HaversineDistanceMeters(lat, lon, node.Latitude, node.Longitude) <= radiusMeters)
                        foundEntities.Add(entity);
                }
            }

            return foundEntities;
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
