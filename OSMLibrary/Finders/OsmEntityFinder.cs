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
            throw new NotImplementedException();
        }

        public IEnumerable<OsmEntity> FindByTag(string key, string? value = null)
        {
            throw new NotImplementedException();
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
