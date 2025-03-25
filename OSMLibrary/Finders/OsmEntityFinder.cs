using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Finders
{
    public class OsmEntityFinder : IOsmFinder<OsmEntity>
    {
        public OsmData data {  get; set; }
        public OsmEntityFinder(OsmData data) 
        {
            if (data == null) 
                throw new ArgumentNullException(nameof(data), "Data cannot be null, must be defined.");

            this.data = data;
        }
        public IEnumerable<OsmEntity> FindByTag(string key)
        {
            return FindByTag(key, null);
        }

        public IEnumerable<OsmEntity> FindByTag(string key, string? value = null)
        {
            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(data.Nodes);
            entities.AddRange(data.Ways);
            entities.AddRange(data.Relations);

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
            throw new NotImplementedException();
        }

        public IEnumerable<OsmEntity> FindNearByRadius(double lat, double lon, double radiusMeters)
        {
            throw new NotImplementedException();
        }
    }
}
