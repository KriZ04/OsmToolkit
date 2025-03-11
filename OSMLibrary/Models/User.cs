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
        public int Id { get; private set; }
        /// <summary>
        /// Name of the <see cref="User"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Initializes a new <see cref="User"/> object.
        /// </summary>
        /// <param name="id">Unique identifier for <see cref="User"/>.</param>
        /// <param name="name">Name of the <see cref="User"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <see cref="Id"/> is equal to or lower than zero.</exception>
        /// <exception cref="ArgumentNullException">Throws if <see cref="Name"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Throw if <see cref="Name"/> is an empty string.</exception>
        public User(int id, string name)
        {
            if (id < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(id), $"{id} cannot be zero or below, it must be greater.");
            }
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name), $"{name} cannot be null.");
            }
            if (name.Trim().Length == 0)
            {
                throw new ArgumentException($"{name} cannot be empty, it must have a value.", nameof(name));
            }

            Id = id;
            Name = name;
        }
    }
}
