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
    public class OsmHeaderTests
    {
        [TestMethod()]
        public void Constructor_WithValidArguments_ShouldCreateOsmHeader()
        {
            // Arrange & Act
            OsmHeader header = new OsmHeader(0.4, "test-generator", "test-copyright", "http://test_attr.org", "http://test_license.org");

            // Assert
            Assert.AreEqual(header.Version, 0.4);
            Assert.AreEqual(header.Generator, "test-generator");
            Assert.AreEqual(header.Copyright, "test-copyright");
            Assert.AreEqual(header.AttributionUrl, "http://test_attr.org");
            Assert.AreEqual(header.LicenseUrl, "http://test_license.org");
        }
            catch (ArgumentNullException)
            {
                Assert.Fail();
            }
        }

        [TestMethod()]
        public void Constructor_WhenVersionIsZero_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmHeader(0, "test-generator", "test-copyright", "http://test_attr.org", "http://test_license.org");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Constructor_WhenVersionIsNegative_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmHeader(-1, "test-generator", "test-copyright", "http://test_attr.org", "http://test_license.org");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void Constructor_WhenGeneratorIsNull_ShouldCreateOsmHeaderWithEmptyGenerator()
        {
            // Arrange & Act
            OsmHeader header = new OsmHeader(0.4, null, "test-copyright", "http://test_attr.org", "http://test_license.org");

            // Assert
            Assert.AreEqual("", header.Generator);
        }

        [TestMethod()]
        public void Constructor_WhenCopyrightIsNull_ShouldCreateOsmHeaderWithEmptyCopyright()
        {
            // Arrange & Act
            OsmHeader header = new OsmHeader(0.4, "test-generator", null, "http://test_attr.org", "http://test_license.org");

            // Assert
            Assert.AreEqual("", header.Copyright);
        }

        [TestMethod()]
        public void Constructor_WhenAttributionIsNull_ShouldCreateOsmHeaderWithEmptyAttribution()
        {
            // Arrange & Act
            OsmHeader header = new OsmHeader(0.4, "test-generator", "test-copyright", null, "http://test_license.org");

            // Assert
            Assert.AreEqual("", header.AttributionUrl);
        }

        [TestMethod()]
        public void Constructor_WhenLicenseIsNull_ShouldCreateOsmHeaderWithEmptyLicense()
        {
            // Arrange & Act
            OsmHeader header = new OsmHeader(0.4, "test-generator", "test-copyright", "http://test_attr.org", null);

            // Assert
            Assert.AreEqual("", header.LicenseUrl);
        }
    }
}