using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Contains additional data about OSM-entities.
    /// </summary>
    public struct Tag
    {
        /// <summary>
        /// Key to category value.
        /// </summary>
        public string Key { get; private set; }
        /// <summary>
        /// Category value.
        /// </summary>
        public string Value { get; private set; }

        /// <summary>
        /// Initializes a new <see cref="Tag"/> struct object.
        /// </summary>
        /// <param name="key">Key to category value.</param>
        /// <param name="value">Category value.</param>
        /// <exception cref="ArgumentNullException">Throws if <see cref="Key"/> or <see cref="Value"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Throws if <see cref="Key"/> or <see cref="Value"/> is an empty string.</exception>
        public Tag(string key, string value)
        {
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key), $"{key} cannot be null.");
            }
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value), $"{value} cannot be null.");
            }
            if (key.Trim().Length == 0)
            {
                throw new ArgumentException($"{key} cannot be empty, it must have a key.", nameof(key));
            }
            if (value.Trim().Length == 0)
            {
                throw new ArgumentException($"{value} cannot be empty, it must have a value.", nameof(value));
            }

            Key = key;
            Value = value;
        }
    }
}
