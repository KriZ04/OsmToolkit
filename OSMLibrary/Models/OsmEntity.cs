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
        public long Id { get; }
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
        /// A read-only collection of key-value pairs representing metadata for this entity.
        /// </summary>
        public IReadOnlyDictionary<string, string> Tags { get; }
        private Dictionary<string, string> _tags = new();

        /// <summary>
        /// Initializes a new <see cref="OsmEntity"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>.</param>
        /// <param name="visible"></param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>.</param>
        /// <param name="changeSet"> </param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>.</param>
        /// <param name="tags"> </param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <see cref="Id"/>, <see cref="Version"/> or <see cref="ChangeSet"/> is equal to or below zero.</exception>
        /// <exception cref="ArgumentNullException">Throws if <see cref="User"/> or <see cref="Tags"/> are null.</exception>
        protected OsmEntity(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags = null)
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

            _tags = tags ?? new Dictionary<string, string>();
            Tags = new Dictionary<string, string>(_tags);

            Id = id;
            Visible = visible;
            Version = version;
            ChangeSet = changeSet;
            Timestamp = timestamp;
            User = user;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <exception cref="ArgumentException"></exception>
        public void AddTag(string key, string value)
        {
            if(string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("", nameof(key));

            _tags[key] = value ?? string.Empty;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool RemoveTag(string key)
        {
            return _tags.Remove(key);
        }
    }
}
