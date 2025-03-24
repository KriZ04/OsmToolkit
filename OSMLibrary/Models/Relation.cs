using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Representation of a geographic feature.
    /// </summary>
    public class Relation : OsmEntity
    {
        /// <summary>
        /// Collection of the <see cref="Relation"/> instance's members.
        /// </summary>
        public List<Member> Members { get; set; }

        /// <summary>
        /// Initializes a new <see cref="Relation"/> object with specified tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active,
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags">Dictionary containing key-value string pairs used to attach metadata to <see cref="OsmEntity"/>, is <c>null</c> by default.</param>
        /// <param name="members">Collection of the <see cref="Relation"/>'s members.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>id</c>, <c>version</c> or <c>changeSet</c> is equal to or below zero,
        /// or if members contain less than one element.</exception>
        /// <exception cref="ArgumentNullException">Throws if <c>user</c> or <c>members</c> are <c>null</c>.</exception>
        public Relation(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags, List<Member> members)
            : base(id, visible, version, changeSet, timestamp, user, tags)
        {
            if (members is null)
            {
                throw new ArgumentNullException(nameof(members), $"{members} cannot be null.");
            }
            if (members.Count < 1)
            {
                throw new ArgumentOutOfRangeException($"{members} cannot have less than one element, must have at least one.");
            }

            Members = members;
        }

        /// <summary>
        /// Initializes a new <see cref="Relation"/> object without specified tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active,
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="members">Collection of the <see cref="Relation"/>'s members.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>id</c>, <c>version</c> or <c>changeSet</c> is equal to or below zero,
        /// or if members contain less than one element.</exception>
        /// <exception cref="ArgumentNullException">Throws if <c>user</c> or <c>members</c> are <c>null</c>.</exception>
        public Relation(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, List<Member> members)
            : this(id, visible, version, changeSet, timestamp, user, null, members) { }
    }
}
