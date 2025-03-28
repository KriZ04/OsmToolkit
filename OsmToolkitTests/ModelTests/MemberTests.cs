using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models;
using OsmToolkit.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.ModelTests
{
    [TestClass()]
    public class MemberTests
    {
        [TestMethod()]
        public void Constructor_WithValidArguments_ShouldCreateMember()
        {
            // Arrange & Act

            Member member = new Member(ReferenceType.node, 1, "from");

            // Assert

            Assert.AreEqual(ReferenceType.node, member.Type);
            Assert.AreEqual(member.ReferenceId, 1);
            Assert.AreEqual(member.Role, "from");
        }

        [TestMethod()]
        public void Constructor_WithValidArgumentsAndRoleAsNull_ShouldCreateMember()
        {
            // Arrange & Act
            Member member = new Member(Models.Enums.ReferenceType.node, 1, null);

            // Assert
            Assert.AreEqual(ReferenceType.node, member.Type);
            Assert.AreEqual(member.ReferenceId, 1);
            Assert.AreEqual(member.Role, string.Empty);
        }

        [TestMethod()]
        public void Constructor_WithRoleAsNull_ShouldSetRoleToEmptyString()
        {
            // Arrange & Act
            Member member = new Member(Models.Enums.ReferenceType.node, 1, null);

            // Assert
            Assert.AreEqual(string.Empty, member.Role);
        }

        [TestMethod()]
        public void Constrctor_WithValidArgumentsWithoutRole_ShouldCreateMember()
        {
            // Arrange & Act
            Member member = new Member(Models.Enums.ReferenceType.node, 1);

            // Assert
            Assert.AreEqual(ReferenceType.node, member.Type);
            Assert.AreEqual(member.ReferenceId, 1);
            Assert.AreEqual(member.Role, string.Empty);
        }

        [TestMethod()]
        public void Member_ReferenceIdEqualToZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new Member(Models.Enums.ReferenceType.node, 0, "from");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }


        [TestMethod()]
        public void Member_ReferenceIdBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new Member(Models.Enums.ReferenceType.node, -1, "from");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}