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
        public void Way_ValidArguments_Success()
        {
            // Arrange
            User user = GetTestUser();
            List<Node> nodes = new List<Node>();
            nodes.Add(new Node(1, true, 1, 1, DateTime.Now, user, null, 0, 0));
            nodes.Add(new Node(2, true, 1, 1, DateTime.Now, user, null, 10, -10));

            // Act
            try
            {
                Way way = new Way(1, true, 1, 1, DateTime.Now, user, null, nodes);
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
            Action actual = () => new Way(1, true, 1, 1, DateTime.Now, user, null, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void Way_LessThanTwoElementsInNodeList_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();
            List<Node> nodes = new List<Node>();
            nodes.Add(new Node(1, true, 1, 1, DateTime.Now, user, null, 0, 0));

            // Act
            Action actual = () => new Way(1, true, 1, 1, DateTime.Now, user, null, nodes);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}