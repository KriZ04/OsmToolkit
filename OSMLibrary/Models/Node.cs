using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Represents a point of interest on earth.
    /// </summary>
    public class Node : OsmEntity
    {
        /// <summary>
        /// Distance north or south of equator.
        /// </summary>
        public decimal Latitude { get; }
        /// <summary>
        /// Distance east or west of prime meridian.
        /// </summary>
        public decimal Longitude { get; }

        /// <summary>
        /// Initializes a new <see cref="Node"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible"></param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>.</param>
        /// <param name="changeSet"></param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags"> </param>
        /// <param name="latitude">Distance north or south of equator.</param>
        /// <param name="longitude">Distance east or west of prime meridian.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if id, version or changeSet is equal to or below zero.</exception>
        /// <exception cref="ArgumentNullException">Throws if <see cref="User"/> or tags are null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <see cref="Latitude"/> is out of the range -90 to 90 or 
        /// <see cref="Longitude"/> is out of the range -180 to 180.</exception>
        public Node(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags, decimal latitude, decimal longitude) 
            : base (id, visible, version, changeSet, timestamp, user, tags ?? new Dictionary<string, string>())
        {
            if (latitude < -90 || latitude > 90)
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), $"{latitude} cannot be out of the range -90 to 90, must be within.");
            }
            if (longitude < -180 || longitude > 180)
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), $"{longitude} cannot be out of the range -180 to 180, must be within.");
            }

            Latitude = latitude;
            Longitude = longitude;
        }
    }
}