using OsmToolkit.Serialization;
using OsmToolkit.Serialization.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkitTests.SerializationTests
{
    [TestClass]
    public class OsmXmlDeserializerTests
    {
        [TestMethod]
        public async Task DeserializeAsync_CreatesOsmHeaderCorrectly()
        {
            // Arrange
            const string osmXml = """
            <osm version="0.6" generator="TestGen" copyright="© OSM" attribution="OSM Attribution" license="ODbL">
              <bounds minlat="10.0" minlon="20.0" maxlat="11.0" maxlon="21.0" />
            </osm>
            """;

            OsmXmlDeserializer deserializer = new();

            // Act
            var result = await deserializer.DeserializeAsync(osmXml);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Header);

            Assert.AreEqual(0.6, result.Header.Version);
            Assert.AreEqual("TestGen", result.Header.Generator);
            Assert.AreEqual("© OSM", result.Header.Copyright);
            Assert.AreEqual("OSM Attribution", result.Header.AttributionUrl);
            Assert.AreEqual("ODbL", result.Header.LicenseUrl);

            Assert.AreEqual(10.0, result.Bounds.MinimumLatitude);
        }
    }
}
