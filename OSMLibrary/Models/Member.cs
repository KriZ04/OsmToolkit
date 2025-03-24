using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using OsmToolkit.Models.Enums;

namespace OsmToolkit.Models
{
    /// <summary>
    /// A <see cref="Member"/> within a <see cref="Relation"/> instance.
    /// </summary>
    public class Member
    {
        /// <summary>
        /// The specified <see cref="OsmEntity"/> type.
        /// </summary>
        public ReferenceType Type { get; set; }
        /// <summary>
        /// A reference to the id of the <see cref="OsmEntity"/> instance.
        /// </summary>
        public long ReferenceId { get; }
        /// <summary>
        /// The specified <see cref="Member"/> role for a <see cref="Relation"/>.
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Initializes a new <see cref="Member"/> object.
        /// </summary>
        /// <param name="type">The specified <see cref="OsmEntity"/> type.</param>
        /// <param name="referenceId">The reference to the id of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="role">The specified <see cref="Member"/> role.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>referenceId</c> is equal to or below 0.</exception>
        /// <exception cref="ArgumentException">Throws if <c>role</c> is <c>null</c> or an empty string.</exception>
        public Member(ReferenceType type, long referenceId, string role)
        {
            if (referenceId < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(referenceId), $"{referenceId} cannot be equal to or less than 0.");
            }
            if (string.IsNullOrWhiteSpace(role))
            {
                throw new ArgumentException($"{role} cannot be null or an empty string.", nameof(role));
            }

            Type = type;
            ReferenceId = referenceId;
            Role = role;
        }
    }
}
