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

        [TestMethod]
        public async Task ParseWay_ValidXml_ParsesCorrectly()
        {
            // Arrange
            var Xml = """
            <osm version="0.6" generator="TestGen" copyright="© OSM" attribution="OSM Attribution" license="ODbL">
              <bounds minlat="10.0" minlon="20.0" maxlat="11.0" maxlon="21.0" />
              <way id="1234" visible="true" version="2" changeset="567" timestamp="2024-03-25T12:00:00Z" user="tester" uid="54321">
                <nd ref="1001"/>
                <nd ref="1002"/>
                <tag k="highway" v="residential"/>
                <tag k="name" v="Test Street"/>
            </way>
            </osm>
            """;

            OsmXmlDeserializer deserializer = new();

            // Act 
            var result = await deserializer.DeserializeAsync(Xml);

            var way = result.Ways[0];

            // Assert
            Assert.AreEqual(1234, way.Id);
            Assert.AreEqual(1001, way.NodeIdReferences.First());
            Assert.AreEqual(1002, way.NodeIdReferences[1]);
            Assert.AreEqual("highway", way.Tags.First().Key);
            Assert.AreEqual("residential", way.Tags.First().Value);
        }
    }
}
