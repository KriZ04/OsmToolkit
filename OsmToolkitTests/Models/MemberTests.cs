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
    public class MemberTests
    {
        [TestMethod()]
        public void Member_ValidArgumentsWithRole_Success()
        {
            // Arrange & Act
            try
            {
                Member member = new Member(Enums.ReferenceType.node, 1, "from");
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void Member_ValidArgumentsWithRoleAsNull_Success()
        {
            // Arrange & Act
            try
            {
                Member member = new Member(Enums.ReferenceType.node, 1, null);
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void Member_ValidArgumentsWithoutRole_Success()
        {
            // Arrange & Act
            try
            {
                Member member = new Member(Enums.ReferenceType.node, 1);
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void Member_ReferenceIdEqualToZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new Member(Enums.ReferenceType.node, 0, "from");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Member_ReferenceIdBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new Member(Enums.ReferenceType.node, -1, "from");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Member_RoleIsNull_ThrowsArgumentException()
        {
            // Arrange & Act
            Action actual = () => new Member(Enums.ReferenceType.node, 1, null);

            // Assert
            Assert.ThrowsException<ArgumentException>(actual);
        }

        [TestMethod()]
        public void Member_RoleIsEmptyString_ThrowsArgumentException()
        {
            // Arrange & Act
            Action actual = () => new Member(Enums.ReferenceType.node, 1, "");

            // Assert
            Assert.ThrowsException<ArgumentException>(actual);
        }
    }
}