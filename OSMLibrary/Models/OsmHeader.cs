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
        /// Current version number of the OSM schema.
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
        public string AttributionUrl { get; }
        /// <summary>
        /// Contains an URL to the copyright owners' license of use.
        /// </summary>5
        public string LicenseUrl { get; }

        /// <summary>
        /// Initiliazes a new <see cref="OsmHeader"/> object.
        /// </summary>
        /// <param name="version">Current version number of the OSM-data.</param>
        /// <param name="generator">Generator used to create the OSM-data. If <c>null</c>, it will be set to <c>"unknown"</c>.</param>
        /// <param name="copyright">Copyright owners of the OSM-data. If <c>null</c>, it will be set to <c>"unknown"</c>.</param>
        /// <param name="attributionUrl">URL to the copyright owners' copyright page. If <c>null</c>, it will be set to <c>"unknown"</c>.</param>
        /// <param name="licenseUrl">URL to the copyright owners' license of use. If <c>null</c>, it will be set to <c>"unknown"</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Throws if <paramref name="version"/> is less than or equal to 0.</exception>
        public OsmHeader(double version, string? generator, string? copyright, string? attributionUrl, string? licenseUrl) 
        {
            if (version <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(version), $"Version must be greater than 0.");
            }

            Version = version;
            Generator = generator ?? string.Empty;
            Copyright = copyright ?? string.Empty;
            AttributionUrl = attributionUrl ?? string.Empty;
            LicenseUrl = licenseUrl ?? string.Empty;
        }
    }
}
