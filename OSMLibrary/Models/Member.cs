using System;
using System.Collections.Generic;
using System.Data;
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
        /// Initializes a new <see cref="Member"/> object without a specified role.
        /// </summary>
        /// <param name="type">The specified <see cref="OsmEntity"/> type.</param>
        /// <param name="referenceId">The reference to the id of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>referenceId</c> is equal to or below 0.</exception>
        public Member(ReferenceType type, long referenceId)
        {
            if (referenceId < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(referenceId), $"{referenceId} cannot be equal to or less than 0.");
            }

            Type = type;
            ReferenceId = referenceId;
            Role = "";
        }

        /// <summary>
        /// Initializes a new <see cref="Member"/> object with a specified role.
        /// </summary>
        /// <param name="type">The specified <see cref="OsmEntity"/> type.</param>
        /// <param name="referenceId">The reference to the id of <see cref="OsmEntity"/>, must be of values above 0.</param>
        /// <param name="role">The specified <see cref="Member"/> role, can be null.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>referenceId</c> is equal to or below 0.</exception>
        public Member(ReferenceType type, long referenceId, string? role) : this(type, referenceId)
        {
            if (role is null)
            {
                role = String.Empty;
            }

            Role = role;
        }
    }
}
