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
    public class OsmFileCoordinateBoundsTests
    {
        [TestMethod()]
        public void OsmFileCoordinateBounds_ValidArguments_Success()
        {
            // Arrange & Act
            try
            {
                OsmFileCoordinateBounds bounds = new OsmFileCoordinateBounds(0, 1, 0, 1);
            }
            // Assert
            catch (ArgumentOutOfRangeException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLatitudeBelowNegative90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(-91, 1, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLatitudeAbovePositive90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(91, 1, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MaximumLatitudeBelowNegative90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, -91, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MaximumLatitudeAbovePositive90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 91, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLongitudeBelowNegative180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 1, -181, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLongitudeAbovePositive180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 1, 181, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MaximumLongitudeBelowNegative180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 1, 0, -181);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MaximumLongitudeAbovePositive180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 1, 0, 181);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLatitudeEqualsMaximumLatitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 0, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLatitudeAboveMaximumLatitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(1, 0, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLongitudeEqualsMaximumLongitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 1, 0, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmFileCoordinateBounds_MinimumLongitudeAboveMaximumLongitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmFileCoordinateBounds(0, 1, 1, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}