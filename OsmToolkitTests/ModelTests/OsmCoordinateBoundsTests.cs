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
    public class OsmCoordinateBoundsTests
    {
        [TestMethod()]
        public void Constructor_WithValidArguments_ShouldCreateOsmCoordinateBounds()
        {
            // Arrange & Act
            OsmCoordinateBounds bounds = new OsmCoordinateBounds(0, 1, 0, 1);

            // Assert
            Assert.AreEqual(bounds.MinimumLatitude, 0);
            Assert.AreEqual(bounds.MaximumLatitude, 1);
            Assert.AreEqual(bounds.MinimumLongitude, 0);
            Assert.AreEqual(bounds.MaximumLongitude, 1);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLatitudeBelowNegative90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(-91, 1, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLatitudeAbovePositive90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(91, 1, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MaximumLatitudeBelowNegative90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, -91, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MaximumLatitudeAbovePositive90_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 91, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLongitudeBelowNegative180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 1, -181, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLongitudeAbovePositive180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 1, 181, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MaximumLongitudeBelowNegative180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 1, 0, -181);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MaximumLongitudeAbovePositive180_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 1, 0, 181);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLatitudeEqualsMaximumLatitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 0, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLatitudeAboveMaximumLatitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(1, 0, 0, 1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLongitudeEqualsMaximumLongitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 1, 0, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmCoordinateBounds_MinimumLongitudeAboveMaximumLongitude_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmCoordinateBounds(0, 1, 1, 0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }
    }
}