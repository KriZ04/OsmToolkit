using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Finders
{
    /// <summary>
    /// Defines additional finder methods to <see cref="IOsmFinder{T}"/> for finding specific <typeparamref name="T"/> instances in an <see cref="OsmData"/> instance.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="OsmEntity"/> instances to find.</typeparam>
    public interface IOsmFinderExtended<T> : IOsmFinder<T> where T : OsmEntity
    {
        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that have a specified id.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderExtended{T}"/> to use and search through.</param>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that have the specified id.</returns>
        OsmData FindByOsmId(OsmData data, long id);

        /// <summary>
        /// Finds <see cref="OsmEntity"/> instances that contain the specified tags in a dictionary with key-value string pairs.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderExtended{T}"/> to use and search through.</param>
        /// <param name="tags">Dictionary containing key-value string pairs describing the metadata of the <see cref="OsmEntity"/> instances.</param>
        /// <returns>An <see cref="OsmData"/> instance with <see cref="OsmEntity"/> instances that contain the specified tags and values.</returns>
        OsmData FindByTags(OsmData data, Dictionary<string, string> tags);

        /// <summary>
        /// Finds the nearest possible <see cref="Node"/> instance from a specified coordinate.
        /// </summary>
        /// <param name="data">Data for <see cref="IOsmFinderExtended{T}"/> to use and search through.</param>
        /// <param name="latitude">Latitude for <see cref="IOsmFinderExtended{T}"/> to search from.</param>
        /// <param name="longitude">Longitude for <see cref="IOsmFinderExtended{T}"/> to search from.</param>
        /// <returns>An <see cref="OsmData"/> instance with the nearest possible <see cref="Node"/> instance.</returns>
        OsmData FindNearest(OsmData data, double lat, double lon);
    }
}
