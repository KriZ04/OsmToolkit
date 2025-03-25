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
    public class RelationTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void Relation_ValidArgumentsWithTags_Success()
        {
            // Arrange
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };
            List<Member> members = new List<Member>();
            members.Add(new Member(Models.Enums.ReferenceType.node, 2, "from"));

            // Act
            try
            {
                Relation relation = new Relation(1, true, 1, 1, DateTime.Now, user, tags, members);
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
        public void Relation_ValidArgumentsWithoutTags_Success()
        {
            // Arrange
            User user = GetTestUser();
            List<Member> members = new List<Member>();
            members.Add(new Member(Models.Enums.ReferenceType.node, 2, "from"));

            // Act
            try
            {
                Relation relation = new Relation(1, true, 1, 1, DateTime.Now, user, members);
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
        public void Relation_MemberListIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            User user = GetTestUser();

            // Act
            Action actual = () => new Relation(1, true, 1, 1, DateTime.Now, user, null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(actual);
        }

        [TestMethod()]
        public void Relation_LessThanOneElementInMemberList_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            User user = GetTestUser();
            List<Member> members = new List<Member>();

            // Act
            Action actual = () => new Relation(1, true, 1, 1, DateTime.Now, user, members);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Relation_AddMemberAfterCreating_ShouldAddMemberToList()
        {

        }
    }
}