using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Represents a map element.
    /// </summary>
    public abstract class OsmEntity
    {
        /// <summary>
        /// Unique identifier for <see cref="OsmEntity"/>.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool Visible { get; set; }
        /// <summary>
        /// Current version number of <see cref="OsmEntity"/>.
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long ChangeSet { get; set; }
        /// <summary>
        /// Last time <see cref="OsmEntity"/> was changed.
        /// </summary>
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// Creator of <see cref="OsmEntity"/>.
        /// </summary>
        public User User { get; set; }
        /// <summary>
        /// Collection of tags.
        /// </summary>
        public ICollection<Tag> Tags { get; set; }

        /// <summary>
        /// Initializes a new <see cref="OsmEntity"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible"></param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>.</param>
        /// <param name="changeSet"></param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags">Collection of <see cref="Tags"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <see cref="Id"/>, <see cref="Version"/> or <see cref="ChangeSet"/> is equal to or below zero.</exception>
        /// <exception cref="ArgumentNullException">Throws if <see cref="User"/> or <see cref="Tags"/> are null.</exception>
        protected OsmEntity(int id, bool visible, int version, long changeSet, DateTime timestamp, User user, ICollection<Tag> tags)
        {
            if (id < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(id), $"{id} cannot be zero or below, it must be greater.");
            }
            if (version < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(version), $"{version} cannot be zero or below, it must be greater.");
            }
            if (changeSet < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(changeSet), $"{changeSet} cannot be zero or below, it must be greater.");
            }
            if (user is null)
            {
                throw new ArgumentNullException(nameof(user), $"{user} cannot be null.");
            }
            if (tags is null)
            {
                throw new ArgumentNullException(nameof(tags), $"{tags} cannot be null.");
            }

            Id = id;
            Visible = visible;
            Version = version;
            ChangeSet = changeSet;
            Timestamp = timestamp;
            User = user;
            Tags = tags;
        }
    }
}
