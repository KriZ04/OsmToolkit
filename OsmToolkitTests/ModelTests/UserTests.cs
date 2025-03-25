using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace OsmToolkit.Models.Tests
{
    [TestClass()]
    public class UserTests
    {
        [TestMethod()]
        public void User_ValidArguments_Success()
        {
            // Arrange & Act
            try
            {
                User user = new User(1, "username");
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void User_IdEqualToZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new User(0, "username");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void User_IdBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new User(-1, "username");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void User_NameIsNull_ThrowsArgumentException()
        {
            // Arrange & Act
            Action actual = () => new User(-1, null);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void User_NameIsEmptyString_ThrowsArgumentException()
        {
            // Arrange & Act
            Action actual = () => new User(-1, "");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}