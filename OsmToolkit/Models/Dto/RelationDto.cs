using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Dto
{
    internal class RelationDto
    {
        public long Id { get; set; }
        public bool Visible { get; set; }
        public int Version { get; set; }
        public long ChangeSet { get; set; }
        public DateTime Timestamp { get; set; }
        public UserDto? User { get; set; }
        public List<MemberDto>? Members { get; set; }
        public Dictionary<string, string>? Tags { get; set; }
    }
}
