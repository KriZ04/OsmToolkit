using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OsmToolkit.Models;

namespace OsmToolkit.Models.Enums
{
    /// <summary>
    /// A set of <see cref="Member"/> roles describing their role inside a <see cref="Relation"/>.
    /// </summary>
    public enum Role
    {
        outer,
        inner,
        from,
        via,
        to
    }
}
