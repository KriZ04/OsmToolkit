using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.ModelTests
{
    [TestClass()]
    public class WayTests
    {
        private User GetTestUser() => new User(1, "username");
        private readonly DateTime _testTime = new DateTime(2025, 1, 1, 12, 15, 30);

        [TestMethod()]
        public void Constructor_WithTagsAndValidArguments_ShouldCreateWayWithTags()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "highway", "tertiary" } };
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(1);
            nodeIdReferences.Add(2);

            // Act
            Way way = new Way(1, true, 1, 1, _testTime, user, tags, nodeIdReferences);

            // Assert
            Assert.AreEqual(1, way.Id);
            Assert.AreEqual(true, way.Visible);
            Assert.AreEqual(1, way.Version);
            Assert.AreEqual(1, way.ChangeSet);
            Assert.AreEqual(_testTime, way.Timestamp);
            Assert.AreEqual("username", way.User.Name);
            Assert.AreEqual(1, way.User.Id);
            Assert.AreEqual(1, way.NodeIdReferences.First());
            Assert.AreEqual(2, way.NodeIdReferences.Last());
            Assert.AreEqual("tertiary", way.Tags["highway"]);

        }

        [TestMethod()]
        public void Constructor_WithoutTagsAndValidArguments_ShouldCreateWayWithEmptyTags()
        {
            // Arrange
            User user = GetTestUser();
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(2);
            nodeIdReferences.Add(3);

            // Act
            Way way = new Way(1, true, 1, 1, _testTime, user, nodeIdReferences);

            // Assert
            Assert.AreEqual(1, way.Id);
            Assert.AreEqual(2, way.NodeIdReferences.First());
            Assert.AreEqual(3, way.NodeIdReferences.Last());
            Assert.IsNotNull(way.Tags);
        }

        [TestMethod()]
        public void Constructor_WhenNodeReferanceIdIsNull_ShouldThrowArgumentNullException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Way(1, true, 1, 1, _testTime, user, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void Constructor_WhitLessThanTwoNodeReferanceIds_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(1);

            // Act
            Action actual = () => new Way(1, true, 1, 1, _testTime, user, nodeIdReferences);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}