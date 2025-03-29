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
    public class NodeTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void Constructor_WithValidArgumentsWithTags_ShouldCreateNode()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };
            var dateTime = new DateTime(2025, 1, 1, 12, 15, 30);

            // Act
            Node node = new Node(1, true, 1, 1, dateTime, user, 0, 0, tags);

            // Assert
            Assert.AreEqual(node.Id, 1);
            Assert.AreEqual(node.Visible, true);
            Assert.AreEqual(node.Version, 1);
            Assert.AreEqual(node.ChangeSet, 1);
            Assert.AreEqual(node.Timestamp, dateTime);
            Assert.AreEqual(node.User, user);
            Assert.AreEqual(node.Tags["amenity"], "restaurant");
            Assert.AreEqual(node.Latitude, 0);
            Assert.AreEqual(node.Longitude, 0);
        }

        [TestMethod()]
        public void Constructor_WithValidArgumentsWithoutTags_ShouldCreateNodeWithEmptyTags()
        {
            // Arrange
            User user = GetTestUser();
            var dateTime = new DateTime(2025, 1, 1, 12, 15, 30);

            // Act
            Node node = new Node(1, true, 1, 1, dateTime, user, 0, 0);

            // Assert
            Assert.AreEqual(node.Id, 1);
            Assert.AreEqual(node.Visible, true);
            Assert.AreEqual(node.Version, 1);
            Assert.AreEqual(node.ChangeSet, 1);
            Assert.AreEqual(node.Timestamp, dateTime);
            Assert.AreEqual(node.User, user);
            Assert.AreEqual(node.Latitude, 0);
            Assert.AreEqual(node.Longitude, 0);
            Assert.IsNotNull(node.Tags);

        }

        [TestMethod()]
        public void Constructor_WithLatitudeBelowNegative90_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, -91, 0, null);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Constructor_WithLatitudeAbovePositive90_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, 91, 0, null);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Constructor_WithLongitudeBelowNegative180_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, 0, -181, null);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Constructor_WithLongitudeAbovePositive180_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, 0, 181, null);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}