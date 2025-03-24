using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Contains user data about OSM-creators.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Unique identifier for <see cref="User"/>.
        /// </summary>
        public long Id { get; }
        /// <summary>
        /// Name of the <see cref="User"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Initializes a new <see cref="User"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="User"/>.</param>
        /// <param name="name">Name of the <see cref="User"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>id</c> is equal to or lower than zero.</exception>
        /// <exception cref="ArgumentException">Throws if <c>name</c> is <c>null</c> or an empty string.</exception>
        public User(long id, string name)
        {
            if (id < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(id), $"{id} cannot be zero or below, it must be greater.");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException($"{name} cannot be null or an empty string.", nameof(name));
            }

            Id = id;
            Name = name;
        }
    }
}
