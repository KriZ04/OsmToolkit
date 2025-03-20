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
        private List<Node> _nodes;
        /// <summary>
        /// Collection of nodes.
        /// </summary>
        public IReadOnlyList<Node> Nodes => _nodes;

        /// <summary>
        /// Initializes a new <see cref="Way"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible"></param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>.</param>
        /// <param name="changeSet"></param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags"></param>
        /// <param name="nodes">Collection of nodes.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if id, version or changeSet is equal to or below zero.</exception>
        /// <exception cref="ArgumentNullException">Throws if <see cref="User"/> or tags are null.</exception>
        /// <exception cref="ArgumentNullException">Throws if nodes is null.</exception>
        /// <exception cref="InvalidOperationException">Throws if nodes contains less than two elements.</exception>
        public Way(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags, List<Node> nodes)
            : base(id, visible, version, changeSet, timestamp, user, tags ?? new Dictionary<string, string>())
        {
            if (nodes is null)
            {
                throw new ArgumentNullException(nameof(nodes), $"{nodes} cannot be null.");
            }
            if (nodes.Count < 2)
            {
                throw new InvalidOperationException($"{nodes} cannot have less than two elements, must have at least two.");
            }

            _nodes = nodes;
        }
    }
}
