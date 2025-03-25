using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Tests
{
    public class TestOsmEntity : OsmEntity
    {
        public TestOsmEntity(long id, bool visible, int version, long changeSet, DateTime timestamp, User user, Dictionary<string, string>? tags = null)
            : base(id, visible, version, changeSet, timestamp, user, tags) { }
    }

    [TestClass()]
    public class OsmEntityTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void OsmEntity_ValidArgumentsWithTags_Success()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };

            // Act
            try
            {
                TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user, tags);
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
        public void OsmEntity_ValidArgumentsWithTagsAsNull_Success()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            try
            {
                TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user, null);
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
        public void OsmEntity_ValidArgumentsWithoutTags_Success()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            try
            {
                TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user);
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
        public void OsmEntity_IdEqualToZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new TestOsmEntity(0, true, 1, 1, DateTime.Now, user);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmEntity_IdBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new TestOsmEntity(-1, true, 1, 1, DateTime.Now, user);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmEntity_VersionEqualToZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new TestOsmEntity(1, true, 0, 1, DateTime.Now, user);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmEntity_VersionBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new TestOsmEntity(1, true, -1, 1, DateTime.Now, user);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmEntity_ChangeSetEqualToZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new TestOsmEntity(1, true, 1, 0, DateTime.Now, user);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmEntity_ChangeSetBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new TestOsmEntity(1, true, 1, -1, DateTime.Now, user);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmEntity_UserIsNull_ThrowsArgumentNullException()
        {
            // Arrange & Act
            Action actual = () => new TestOsmEntity(1, true, 1, 1, DateTime.Now, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void AddTag_ValidKeyValue_AddsNewTag()
        {
            // Arrange
            User user = GetTestUser();
            TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user);

            // Act
            osmEntity.AddTag("amenity", "restaurant");

            // Assert
            Assert.AreEqual("restaurant", osmEntity.Tags["amenity"]);
        }

        [TestMethod()]
        public void AddTag_ValidKeyValue_UpdatesExistingTag()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };
            TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user, tags);

            // Act
            osmEntity.AddTag("amenity", "bar");

            // Assert
            Assert.AreEqual("bar", osmEntity.Tags["amenity"]);
        }

        [TestMethod()]
        public void AddTag_KeyIsNull_ThrowsArgumentException()
        {
            // Arrange
            User user = GetTestUser();
            TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user);

            // Act
            Action actual = () => osmEntity.AddTag(null, "restaurant");

            // Assert
            Assert.ThrowsException<ArgumentException>(actual);
        }

        [TestMethod()]
        public void AddTag_KeyIsEmptyString_ThrowsArgumentException()
        {
            // Arrange
            User user = GetTestUser();
            TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user);

            // Act
            Action actual = () => osmEntity.AddTag("", "restaurant");

            // Assert
            Assert.ThrowsException<ArgumentException>(actual);
        }

        [TestMethod()]
        public void RemoveTag_KeyExists_True()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };
            TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user, tags);

            // Act
            bool actual = osmEntity.RemoveTag("amenity");

            // Assert
            Assert.IsTrue(actual);
        }

        [TestMethod()]
        public void RemoveTag_KeyNotExists_False()
        {
            // Arrange
            User user = GetTestUser();
            TestOsmEntity osmEntity = new TestOsmEntity(1, true, 1, 1, DateTime.Now, user);

            // Act
            bool actual = osmEntity.RemoveTag("amenity");

            // Assert
            Assert.IsFalse(actual);
        }
    }
}