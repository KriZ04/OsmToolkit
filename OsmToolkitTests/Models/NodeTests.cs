using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Tests
{
    [TestClass()]
    public class NodeTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void Node_ValidArgumentsWithTags_Success()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };

            // Act
            try
            {
                Node node = new Node(1, true, 1, 1, DateTime.Now, user, tags, 0, 0);
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
            catch (ArgumentNullException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void Node_ValidArgumentsWithoutTags_Success()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            try
            {
                Node node = new Node(1, true, 1, 1, DateTime.Now, user, 0, 0);
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
            catch (ArgumentNullException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void Node_LatitudeBelowNegative90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, null, -91, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Node_LatitudeAbovePositive90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, null, 91, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Node_LongitudeBelowNegative180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, null, 0, -181);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Node_LongitudeAbovePositive180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Node(1, true, 1, 1, DateTime.Now, user, null, 0, 181);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}