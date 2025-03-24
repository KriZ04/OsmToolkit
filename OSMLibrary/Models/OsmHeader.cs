using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models
{
    /// <summary>
    /// Represents the header of the OSM-data, describing where it was generated and information about copyright.
    /// </summary>
    public class OsmHeader
    {
        /// <summary>
        /// Current version number of the OSM-data.
        /// </summary>
        public double Version { get; }
        /// <summary>
        /// Describes the generator used to create the OSM-data.
        /// </summary>
        public string Generator { get; }
        /// <summary>
        /// Describes the copyright owners of the OSM-data.
        /// </summary>
        public string Copyright { get; }
        /// <summary>
        /// Contains an URL to the copyright owners' copyright page.
        /// </summary>
        public string Attribution { get; }
        /// <summary>
        /// Contains an URL to the copyright owners' license of use.
        /// </summary>
        public string License { get; }

        /// <summary>
        /// Initiliazes a new <see cref="OsmHeader"/> object.
        /// </summary>
        /// <param name="version">Current version number of the OSM-data.</param>
        /// <param name="generator">Generator used to create the OSM-data.</param>
        /// <param name="copyright">Copyright owners of the OSM-data.</param>
        /// <param name="attribution">URL to the copyright owners' copyright page.</param>
        /// <param name="license">URL to the copyright owners' license of use.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <c>version</c> is equal to or less than 0.</exception>
        /// <exception cref="ArgumentNullException">Throws if <c>generator</c>, <c>copyright</c>, <c>attribution</c> or <c>license</c> is <c>null</c>.</exception>
        public OsmHeader(double version, string generator, string copyright, string attribution, string license) 
        {
            if (version <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(version), $"{version} cannot be equal to or less than 0.");
            }
            if (generator is null)
            {
                throw new ArgumentNullException(nameof(generator), $"{nameof(generator)} cannot be null.");
            }
            if (copyright is null)
            {
                throw new ArgumentNullException(nameof(copyright), $"{nameof(copyright)} cannot be null.");
            }
            if (attribution is null)
            {
                throw new ArgumentNullException(nameof(copyright), $"{nameof(copyright)} cannot be null.");
            }
            if (license is null)
            {
                throw new ArgumentNullException(nameof(copyright), $"{nameof(copyright)} cannot be null.");
            }

            Version = version;
            Generator = generator;
            Copyright = copyright;
            Attribution = attribution;
            License = license;
        }
    }
}
