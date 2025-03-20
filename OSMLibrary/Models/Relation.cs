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
        /// Collection of members.
        /// </summary>
        public ICollection<Member> Members { get; set; }

        /// <summary>
        /// Initializes a new <see cref="Relation"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible"></param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>.</param>
        /// <param name="changeSet"></param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags"> </param>
        /// <param name="members">Collection of members.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if id, version or changeSet is equal to or below zero.</exception>
        /// <exception cref="ArgumentNullException">Throws if <see cref="User"/> or tags are null.</exception>
        /// <exception cref="ArgumentNullException">Throws if members is null.</exception>
        /// <exception cref="InvalidOperationException">Throws if members contains less than one element.</exception>
        public Relation(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags, ICollection<Member> members)
            : base(id, visible, version, changeSet, timestamp, user, tags ?? new Dictionary<string, string>())
        {
            if (members is null)
            {
                throw new ArgumentNullException(nameof(members), $"{members} cannot be null.");
            }
            if (members.Count < 1)
            {
                throw new InvalidOperationException($"{members} cannot have less than one element, must have at least one.");
            }

            Members = members;
        }
    }
}
