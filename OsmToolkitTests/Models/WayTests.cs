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
    public class WayTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void Way_ValidArgumentsWithTags_Success()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "highway", "tertiary" } };
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(1);
            nodeIdReferences.Add(2);

            // Act
            try
            {
                Way way = new Way(1, true, 1, 1, DateTime.Now, user, tags, nodeIdReferences);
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
        public void Way_ValidArgumentsWithoutTags_Success()
        {
            // Arrange
            User user = GetTestUser();
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(2);
            nodeIdReferences.Add(3);

            // Act
            try
            {
                Way way = new Way(1, true, 1, 1, DateTime.Now, user, nodeIdReferences);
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
        public void Way_NodeListIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Way(1, true, 1, 1, DateTime.Now, user, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void Way_LessThanTwoElementsInNodeList_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(1);

            // Act
            Action actual = () => new Way(1, true, 1, 1, DateTime.Now, user, nodeIdReferences);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}