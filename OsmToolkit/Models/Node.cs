using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsmToolkit
{
    /// <summary>
    /// Represents a point of interest on earth.
    /// </summary>
    public class Node : OsmEntity
    {
        /// <summary>
        /// Distance north or south of equator, within the range of -90 to 90.
        /// </summary>
        [JsonPropertyName("lat"), JsonPropertyOrder(6)]
        public double Latitude { get; }
        /// <summary>
        /// Distance east or west of prime meridian, within the range of -180 to 180.
        /// </summary>
        [JsonPropertyName("lon"), JsonPropertyOrder(7)]
        public double Longitude { get; }

        /// <summary>
        /// Initializes a new <see cref="Node"/> object without specified tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active.
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="latitude">Distance north or south of equator, must be within the range of -90 to 90.</param>
        /// <param name="longitude">Distance east or west of prime meridian, must be within the range of -180 to 180.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/>, <paramref name="version"/> or <paramref name="changeSet"/> is less than or equal to 0,
        /// or if <paramref name="latitude"/> is out of the range -90 to 90 or <paramref name="longitude"/> is out of the range -180 to 180.</exception>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="user"/> is <c>null</c>.</exception>
        public Node(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, double latitude, double longitude)
            : this(id, visible, version, changeSet, timestamp, user, latitude, longitude, tags: null) { }

        [JsonConstructor]
        /// <summary>
        /// Initializes a new <see cref="Node"/> object with specified tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active.
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>        
        /// <param name="tags"> Optional dictionary containing key-value string pairs used to attach metadata to the <see cref="OsmEntity"/>. If not provided or <c>null</c>, an empty dictionary is used by default. </param>
        /// <param name="latitude">Distance north or south of equator, must be within the range of -90 to 90.</param>
        /// <param name="longitude">Distance east or west of prime meridian, must be within the range of -180 to 180.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/>, <paramref name="version"/> or <paramref name="changeSet"/> is less than or equal to 0,
        /// or if <paramref name="latitude"/> is out of the range -90 to 90 or <paramref name="longitude"/> is out of the range -180 to 180.</exception>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="user"/> is <c>null</c>.</exception>
        public Node(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, double latitude, double longitude, Dictionary<string, string>? tags = null) 
            : base(id, visible, version, changeSet, timestamp, user, tags)
        {
            if (latitude < -90 || latitude > 90)
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), $"Latitude must be within the range -90 to 90.");
            }
            if (longitude < -180 || longitude > 180)
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), $"Longitude must be within the range -180 to 180.");
            }

            Latitude = latitude;
            Longitude = longitude;
        }
    }
}