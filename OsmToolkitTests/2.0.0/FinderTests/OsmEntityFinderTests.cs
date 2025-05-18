using OsmToolkit.Factories;
using OsmToolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OsmToolkit.Finders;

namespace OsmToolkitTests._2._0._0.FinderTests
{
    [TestClass()]
    public class OsmEntityFinderTests
    {
        private OsmData? _osmData;

        [TestInitialize()]
        public void Setup()
        {
            var user = new User(1, "JaneDoe");
            var factory = new OsmEntityFactory();

            var header = new OsmHeader(0.6, "UnitTestGen", "OSM Testers", "https://osm.test/copyright", "https://osm.test/license");
            var bounds = new OsmCoordinateBounds(40.0, -76.0, 42.0, -73.0);

            // In-reach nodes
            var node1 = factory.CreateNode(1, true, 1, 1, DateTime.UtcNow, user,
                40.7128, -74.0060, new Dictionary<string, string> { { "highway", "traffic_signals" } });

            var node2 = factory.CreateNode(2, true, 1, 2, DateTime.UtcNow, user,
                40.7130, -74.0058, new Dictionary<string, string> { { "amenity", "bar" } });

            var node3 = factory.CreateNode(3, true, 1, 3, DateTime.UtcNow, user,
                40.7135, -74.0050);

            var node3_5 = factory.CreateNode(10, true, 1, 10, DateTime.UtcNow, user,
                 40.7134, -74.0056);

            // Connected but out-of-reach
            var node4 = factory.CreateNode(4, true, 1, 4, DateTime.UtcNow, user,
                40.7200, -74.0000);

            var node5 = factory.CreateNode(5, true, 1, 5, DateTime.UtcNow, user,
                40.7220, -73.9980);

            var node6 = factory.CreateNode(6, true, 1, 6, DateTime.UtcNow, user,
                40.7250, -73.9950, new Dictionary<string, string> { { "name", "Node Six" } });

            // Far disconnected node
            var nodeFar = factory.CreateNode(990, true, 1, 99, DateTime.UtcNow, user,
                41.5, -74.5, new Dictionary<string, string> { { "name", "FarAway" } });

            // Way within reach
            var way = factory.CreateWay(101, true, 1, 10, DateTime.UtcNow, user,
                new List<long> { node1.Id, node2.Id, node3.Id }, new Dictionary<string, string> { { "highway", "residential" } });

            var way2 = factory.CreateWay(110, true, 1, 10, DateTime.UtcNow, user,
                new List<long> { node3.Id, node3_5.Id },
                new Dictionary<string, string> { { "highway", "residential" } });

            // Way connecting to far but distant nodes
            var way102 = factory.CreateWay(102, true, 1, 11, DateTime.UtcNow, user,
                new List<long> { node3.Id, node4.Id, node5.Id });

            var way103 = factory.CreateWay(103, true, 1, 12, DateTime.UtcNow, user,
                new List<long> { node5.Id, node6.Id },
                new Dictionary<string, string> { { "highway", "service" } });

            // Truly far way
            var wayFar = factory.CreateWay(991, true, 1, 99, DateTime.UtcNow, user,
                new List<long> { nodeFar.Id, 7 });

            var wayFar2 = factory.CreateWay(991, true, 1, 99, DateTime.UtcNow, user,
                new List<long> { 8, 9 });

            // In-reach relation
            var relation = factory.CreateRelation(201, true, 1, 20, DateTime.UtcNow, user,
                new List<Member>
                {
                    new Member(ReferenceType.way, way.Id, "path"),
                    new Member(ReferenceType.node, node2.Id, "stop")
                },
                new Dictionary<string, string> { { "type", "route" } });

            // Relation tied to way103 (beyond reach)
            var relationFarChain = factory.CreateRelation(202, true, 1, 21, DateTime.UtcNow, user,
                new List<Member>
                {
                    new Member(ReferenceType.way, way103.Id, "segment"),
                    new Member(ReferenceType.node, node6.Id, "stop")
                },
                new Dictionary<string, string> { { "type", "route" }, { "name", "FarRoute" } });

            var relationFar = factory.CreateRelation(993, true, 1, 99, DateTime.UtcNow, user,
                new List<Member> { new Member(ReferenceType.way, wayFar.Id, "outer") },
                new Dictionary<string, string> { { "type", "boundary" } });

            _osmData = new OsmData(
                header,
                bounds,
                new[] { node1, node2, node3, node3_5, node4, node5, node6, nodeFar },
                new[] { way, way102, way103, wayFar, wayFar2, way2 },
                new[] { relation, relationFarChain, relationFar });
        }

        [TestMethod()]
        public void FindByOsmId_WhenValidId_ShouldReturnOsmData()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            var results = finder.FindByOsmId(_osmData, 1);

            // Assert
            Assert.IsTrue(results is not null);
            Assert.IsTrue(results is OsmData);
        }

        [TestMethod()]
        public void FindByOsmId_WhenIdIsOne_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            var results = finder.FindByOsmId(_osmData, 1);

            var expectedIds = new[] { 1L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            Assert.AreEqual(1, entities.Count);

            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByOsmId_WhenIdIsHundredOne_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            var results = finder.FindByOsmId(_osmData, 101);

            var expectedIds = new[] { 101L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            Assert.AreEqual(1, entities.Count);

            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByOsmId_WhenIdIsTwoHundredOne_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            var results = finder.FindByOsmId(_osmData, 201);

            var expectedIds = new[] { 201L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            Assert.AreEqual(1, entities.Count);

            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByOsmId_WhenDataIsNullAndIdIsValid_ShouldThrowArgumentNullException()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            Action actual = () => finder.FindByOsmId(null, 1);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void FindByOsmId_WhenIdIsZero_ShouldThrowArgumenOutOfRangeException()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            Action actual = () => finder.FindByOsmId(_osmData, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void FindByOsmId_WhenIdIsBelowZero_ShouldThrowArgumenOutOfRangeException()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            Action actual = () => finder.FindByOsmId(_osmData, -1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void FindByTags_WhenValidKeyAndEmptyValue_ShouldReturnOsmData()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("amenity", "");

            // Act
            var results = finder.FindByTags(_osmData, tags);

            // Assert
            Assert.IsTrue(results is not null);
            Assert.IsTrue(results is OsmData);
        }

        [TestMethod()]
        public void FindByTags_ValidKeyAndValue_ShouldReturnOsmData()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("amenity", "bar");

            // Act
            var results = finder.FindByTags(_osmData, tags);

            // Assert
            Assert.IsTrue(results is not null);
            Assert.IsTrue(results is OsmData);
        }

        [TestMethod()]
        public void FindByTags_WhenKeyIsAmenity_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("amenity", "");

            // Act
            var results = finder.FindByTags(_osmData, tags);

            var expectedIds = new[] { 2L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByTags_WhenKeyIsHighway_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("highway", "");

            // Act
            var results = finder.FindByTags(_osmData, tags);

            var expectedIds = new[] { 101L, 110L, 103L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByTags_WhenKeyIsTypeAndValueIsRoute_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("type", "route");

            // Act
            var results = finder.FindByTags(_osmData, tags);

            var expectedIds = new[] { 201L, 202L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByTags_WhenKeysAreTypeAndNameAndValuesAreRouteAndFarRoute_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("type", "route");
            tags.Add("name", "FarRoute");

            // Act
            var results = finder.FindByTags(_osmData, tags);

            var expectedIds = new[] { 202L };

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            // Assert
            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindByTags_WhenDataIsNullAndKeyIsValid_ShouldThrowArgumentNullException()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();
            Dictionary<string, string> tags = new Dictionary<string, string>();
            tags.Add("amenity", "");

            // Act
            Action actual = () => finder.FindByTags(null, tags);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void FindByTags_WhenTagsIsNull_ShouldThrowArgumentNullException()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            Action actual = () => finder.FindByTags(_osmData, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void FindNearest_WhenValidArgumentsAtNodeCoordinate_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            double lat = 40.7128, lon = -74.0060;
            var results = finder.FindNearest(_osmData, lat, lon);

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            var expectedIds = new[] { 1L };

            var unexpectedIds = new[] { 2L, 3L, 10L, 4L, 5L, 6L, 7L, 101L, 102L, 103L, 110L, 201L, 202L, 991L, 992L, 993L };

            // Assert
            Assert.AreEqual(1, entities.Count);

            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));

            foreach (var id in unexpectedIds)
                Assert.IsFalse(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindNearest_WhenValidArgumentsAreNotAtNodeCoordinate_ShouldReturnExpectedResults()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            double lat = 40.7129, lon = -74.0058;
            var results = finder.FindNearest(_osmData, lat, lon);

            List<OsmEntity> entities = new List<OsmEntity>();
            entities.AddRange(results.Nodes);
            entities.AddRange(results.Ways);
            entities.AddRange(results.Relations);

            var expectedIds = new[] { 2L };

            var unexpectedIds = new[] { 1L, 3L, 10L, 4L, 5L, 6L, 7L, 101L, 102L, 103L, 110L, 201L, 202L, 991L, 992L, 993L };

            // Assert
            Assert.AreEqual(1, entities.Count);

            foreach (var id in expectedIds)
                Assert.IsTrue(entities.Any(e => e.Id == id));

            foreach (var id in unexpectedIds)
                Assert.IsFalse(entities.Any(e => e.Id == id));
        }

        [TestMethod()]
        public void FindNearest_WhenDataIsNull_ShouldThrowArgumentNullException()
        {
            // Arrange
            OsmEntityFinder finder = new OsmEntityFinder();

            // Act
            double lat = 40.7128, lon = -74.0060;
            Action actual = () => finder.FindNearest(null, lat, lon);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }
    }
}
