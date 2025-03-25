using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Represents the latitude and longitude bounds for OSM-data.
    /// </summary>
    public class OsmFileCoordinateBounds
    {
        /// <summary>
        /// Minimum distance north or south of equator, within the range of -90 to 90.
        /// </summary>
        public double MinimumLatitude { get; }
        /// <summary>
        /// Maximum distance north or south of equator, within the range of -90 to 90.
        /// </summary>
        public double MaximumLatitude { get; }
        /// <summary>
        /// Minimum distance east or west of prime meridian, within the range of -180 to 180.
        /// </summary>
        public double MinimumLongitude { get; }
        /// <summary>
        /// Maximum distance east or west of prime meridian, within the range of -180 to 180.
        /// </summary>
        public double MaximumLongitude { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OsmFileCoordinateBounds"/> class.
        /// </summary>
        /// <param name="minimumLatitude">Minimum distance north or south of equator, within the range of -90 to 90.</param>
        /// <param name="maximumLatitude">Maximum distance north or south of equator, within the range of -90 to 90.</param>
        /// <param name="minimumLongitude">Minimum distance east or west of prime meridian, within the range of -180 to 180.</param>
        /// <param name="maximumLongitude">Maximum distance east or west of prime meridian, within the range of -180 to 180.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>minimumLatitude</c> or <c>maximumLatitude</c> is out of the range -90 to 90, <c>minimumLongitude</c> or <c>maximumLongitude</c> is out of the range -180 to 180,
        /// <c>minimumLatitude</c> is equal to or greater than <c>maximumLatitude</c> or <c>minimumLongitude</c> is equal to or greater than <c>maximumLongitude</c>.</exception>
        public OsmFileCoordinateBounds(double minimumLatitude, double maximumLatitude, double minimumLongitude, double maximumLongitude) 
        {
            if (minimumLatitude < -90 || minimumLatitude > 90)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumLatitude), $"{minimumLatitude} cannot be out of the range -90 to 90, must be within.");
            }
            if (maximumLatitude < -90 || maximumLatitude > 90)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumLatitude), $"{maximumLatitude} cannot be out of the range -90 to 90, must be within.");
            }
            if (minimumLongitude < -180 || minimumLongitude > 180)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumLongitude), $"{minimumLongitude} cannot be out of the range -180 to 180, must be within.");
            }
            if (maximumLongitude < -180 || maximumLongitude > 180)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumLongitude), $"{maximumLongitude} cannot be out of the range -180 to 180, must be within.");
            }
            if (minimumLatitude >= maximumLatitude)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumLatitude), $"{minimumLatitude} cannot be greater than {nameof(maximumLatitude)}: {maximumLatitude}.");
            }
            if (minimumLongitude >= maximumLongitude)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumLongitude), $"{minimumLongitude}  cannot be greater than {nameof(maximumLongitude)}: {maximumLongitude}.");
            }

            MinimumLatitude = minimumLatitude;
            MaximumLatitude = maximumLatitude;
            MinimumLongitude = minimumLongitude;
            MaximumLongitude = maximumLongitude;
        }
    }
}
