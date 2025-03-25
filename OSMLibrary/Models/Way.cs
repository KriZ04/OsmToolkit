using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Connection between two or more nodes.
    /// </summary>
    public class Way : OsmEntity
    {
        private List<long> _nodeIdReferences;
        /// <summary>
        /// A read-only list of reference ids containing the <see cref="Way"/>'s nodes.
        /// </summary>
        public IReadOnlyList<long> NodeIdReferences => _nodeIdReferences;

        /// <summary>
        /// Initializes a new <see cref="Way"/> object without specified tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active.
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="nodeIdReferences">List of reference ids containing the <see cref="Way"/>'s nodes.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/>, <paramref name="version"/> or <paramref name="changeSet"/> is less than or equal to 0,
        /// or if <paramref name="nodeIdReferences"/> contains less than two elements.</exception>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="user"/> or <paramref name="nodeIdReferences"/> is <c>null</c>.</exception>
        public Way(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, List<long> nodeIdReferences)
            : this(id, visible, version, changeSet, timestamp, user, null, nodeIdReferences) { }

        /// <summary>
        /// Initializes a new <see cref="Way"/> object with specified tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active.
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags">Dictionary containing key-value string pairs used to attach metadata to <see cref="OsmEntity"/>, is <c>null</c> by default.</param>
        /// <param name="nodeIdReferences">List of reference ids containing the <see cref="Way"/>'s nodes.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/>, <paramref name="version"/> or <paramref name="changeSet"/> is less than or equal to 0,
        /// or if <paramref name="nodeIdReferences"/> contains less than two elements.</exception>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="user"/> or <paramref name="nodeIdReferences"/> is <c>null</c>.</exception>
        public Way(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags, List<long> nodeIdReferences)
            : base(id, visible, version, changeSet, timestamp, user, tags)
        {
            if (nodeIdReferences is null)
            {
                throw new ArgumentNullException(nameof(nodeIdReferences), $"NodeIdReferences cannot be null.");
            }
            if (nodeIdReferences.Count < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(nodeIdReferences), $"NodeIdReferences must have at least two elements.");
            }

            _nodeIdReferences = nodeIdReferences;
        }
    }
}
