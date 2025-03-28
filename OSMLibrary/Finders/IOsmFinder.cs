using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Finders
{
    public interface IOsmFinder<T> where T : OsmEntity
    {
        IEnumerable<T> FindByTag(string key);
        IEnumerable<T> FindByTag(string key, string? value = null);
        IEnumerable<T> FindNearByPathDistance(double lat, double lon, double distanceMeters);
        IEnumerable<T> FindNearByRadius(double lat, double lon, double radiusMeters);
    }
}
