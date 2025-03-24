using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    public class OsmHeader
    {
        public decimal Version { get; }
        public string Generator { get; }
        public string Copyright { get; }
        public string Attribution { get; }
        public string License { get; }

        public OsmHeader(decimal version, string generator, string copyright, string attribution, string license) 
        {
            if (version < 0)
            {
                throw new ArgumentOutOfRangeException("");
            }
            if (generator is null)
            {
                throw new ArgumentNullException("");
            }
            if (copyright is null)
            {
                throw new ArgumentNullException("");
            }
            if (attribution is null)
            {
                throw new ArgumentNullException("");
            }
            if (license is null)
            {
                throw new ArgumentNullException("");
            }

            Version = version;
            Generator = generator;
            Copyright = copyright;
            Attribution = attribution;
            License = license;
        }
    }
}
