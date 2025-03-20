using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// A <see cref="Member"/> within a <see cref="Relation"/>.
    /// </summary>
    public class Member
    {
        /// <summary>
        /// <see cref="OsmEntity"/> type.
        /// </summary>
        public ReferenceType Type { get; set; }
        /// <summary>
        /// Object-reference to <see cref="OsmEntity"/>.
        /// </summary>
        public long ReferenceId { get; }
        /// <summary>
        /// <see cref="Member"/> role.
        /// </summary>
        public Role Role { get; set; }

        /// <summary>
        /// Initializes a new <see cref="Member"/> object.
        /// </summary>
        /// <param name="type"><see cref="OsmEntity"/> type.</param>
        /// <param name="reference">Object-reference to <see cref="OsmEntity"/>.</param>
        /// <param name="role"><see cref="Member"/> role.</param>
        /// <exception cref="ArgumentNullException">Throws if <see cref="Reference"/> is null.</exception>
        public Member(ReferenceType type, long referenceId, Role role)
        {
            if (referenceId < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(referenceId), $"{referenceId} cannot be less than 0.");
            }

            ReferenceType Type = type;
            ReferenceId = referenceId;
            Role = role;
        }
    }
}
