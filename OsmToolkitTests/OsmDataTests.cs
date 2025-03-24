using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit;
using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Tests
{
    [TestClass()]
    public class OsmDataTests
    {
        [TestMethod()]
        public void OsmData_ValidArgumentsWithoutOsmEntities_Success()
        {
            // Arrange
            OsmHeader header = new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
                    "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");
            OsmFileCoordinateBounds bounds = new OsmFileCoordinateBounds(0, 1, 0, 1);

            // Act
            try
            {
                OsmData data = new OsmData(header, bounds);
            }
            // Assert
            catch (ArgumentNullException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void OsmData_ValidArgumentsWithOsmEntities_Success()
        {
            // Arrange
            User user = new User(1, "username");
            OsmHeader header = new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
                    "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");
            OsmFileCoordinateBounds bounds = new OsmFileCoordinateBounds(0, 1, 0, 1);
            List<Node> nodes = new List<Node> { new Node(1, true, 1, 1, DateTime.Now, user, 0, 0), new Node(2, true, 1, 1, DateTime.Now, user, 0, 0) };
            List<Way> ways = new List<Way> { new Way(1, true, 1, 1, DateTime.Now, user, new List<long> { 1, 2 }) };
            List<Relation> relations = new List<Relation> { new Relation(1, true, 1, 1, DateTime.Now, user, new List<Member> { new Member(Models.Enums.ReferenceType.node, 1, "from") }) };

            // Act
            try
            {
                OsmData data = new OsmData(header, bounds, nodes, ways, relations);
            }
            // Assert
            catch (ArgumentNullException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void OsmData_HeaderIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            OsmFileCoordinateBounds bounds = new OsmFileCoordinateBounds(0, 1, 0, 1);

            // Act
            Action actual = () => new OsmData(null, bounds);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void OsmData_BoundsIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            OsmHeader header = new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
                    "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");

            // Act
            Action actual = () => new OsmData(header, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }
    }
}