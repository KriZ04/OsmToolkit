using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OsmToolkit
{
    /// <summary>
    /// Represents a map element.
    /// </summary>
    public abstract class OsmEntity
    {
        private Dictionary<string, string> _tags = new();
        /// <summary>
        /// A read-only dictionary of key-value string pairs representing metadata for <see cref="OsmEntity"/>.
        /// </summary>
        [JsonPropertyName("tags"), JsonPropertyOrder(8)]
        public IReadOnlyDictionary<string, string> Tags => _tags;

        /// <summary>
        /// Unique identifier for <see cref="OsmEntity"/>.
        /// </summary>
        [JsonPropertyName("id"), JsonPropertyOrder(0)]
        public long Id { get; }
        /// <summary>
        /// Indicates whether the <see cref="OsmEntity"/> is currently visible or active,
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.
        /// </summary>
        [JsonPropertyName("visible"), JsonPropertyOrder(1)]
        public bool Visible { get; set; }
        /// <summary>
        /// Current version number of <see cref="OsmEntity"/>.
        /// </summary>
        [JsonPropertyName("version"), JsonPropertyOrder(2)]
        public int Version { get; set; }
        /// <summary>
        /// Id of the set of changes the <see cref="OsmEntity"/> was last modified in.
        /// </summary>
        [JsonPropertyName("changeset"), JsonPropertyOrder(3)]
        public long ChangeSet { get; set; }
        /// <summary>
        /// Last time <see cref="OsmEntity"/> was changed.
        /// </summary>
        [JsonPropertyName("timestamp"), JsonPropertyOrder(4)]
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// Creator of <see cref="OsmEntity"/>.
        /// </summary>
        [JsonPropertyName("user"), JsonPropertyOrder(5)]
        public User User { get; set; }

        /// <summary>
        /// Initializes a new <see cref="OsmEntity"/> object with no tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active,
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>, cannot be <c>empty</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/>, <paramref name="version"/> or <paramref name="changeSet"/> is less than or equal to 0.</exception>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="user"/> is <c>null</c>.</exception>
        protected OsmEntity(long id, bool visible, int version, long changeSet, DateTime timestamp, User user)
        {
            if (id < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(id), $"Id must be greater than 0.");
            }
            if (version < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(version), $"Version must be greater than 0.");
            }
            if (changeSet < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(changeSet), $"ChangeSet must be greater than 0.");
            }
            if (user is null)
            {
                throw new ArgumentNullException(nameof(user), $"User cannot be null, must be defined.");
            }

            Id = id;
            Visible = visible;
            Version = version;
            ChangeSet = changeSet;
            Timestamp = timestamp;
            User = user;
            _tags = new Dictionary<string, string>();
        }

        /// <summary>
        /// Initializes a new <see cref="OsmEntity"/> object with tags.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="visible">Indicates whether the <see cref="OsmEntity"/> is currently visible or active.
        /// <c>true</c> if it is still part of the active map data, or <c>false</c> if otherwise.</param>
        /// <param name="version">Current version number of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="changeSet">The id of the set of changes the <see cref="OsmEntity"/> was modified in, must be of values above 0.</param>
        /// <param name="timestamp">Last time <see cref="OsmEntity"/> was changed.</param>
        /// <param name="user">Creator of <see cref="OsmEntity"/>, cannot be <c>null</c>.</param>
        /// <param name="tags"> Optional dictionary containing key-value string pairs used to attach metadata to the <see cref="OsmEntity"/>. If not provided or <c>null</c>, an empty dictionary is used by default. </param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="id"/>, <paramref name="version"/> or <paramref name="changeSet"/> is less than or equal to 0.</exception>
        /// <exception cref="ArgumentNullException">Throws if <paramref name="user"/> is <c>null</c>.</exception>
        protected OsmEntity(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags = null)
            : this(id, visible, version, changeSet, timestamp, user)
        {
            _tags = tags ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// Adds or updates a single key-value pair containing metadata for <see cref="OsmEntity"/>.
        /// </summary>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c>  or an empty string.</param>
        /// <param name="value">The value describing the corresponding metadata, if <c>null</c> it will be set as an empty string.</param>
        /// <exception cref="ArgumentException">Throws if <paramref name="key"/> is <c>null</c> or an empty string.</exception>
        public void AddTag(string key, string value)
        {
            if(string.IsNullOrWhiteSpace(key))
                throw new ArgumentException($"{key} cannot be null or empty string.", nameof(key));

            _tags[key] = value ?? string.Empty;
        }
        /// <summary>
        /// Removes a single key-value pair containing metadata for <see cref="OsmEntity"/>.
        /// </summary>
        /// <param name="key">The key value to access the corresponding metadata, cannot be <c>null</c> or an empty string.</param>
        /// <returns><c>true</c> if removal is successful; otherwise, <c>false</c>.</returns>
        public bool RemoveTag(string key)
        {
            return _tags.Remove(key);
        }
    }
}
