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
    public class OsmHeaderTests
    {
        [TestMethod()]
        public void OsmHeader_ValidArguments_Success()
        {
            // Arrange & Act
            try
            {
                OsmHeader header = new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
                    "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");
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
        public void OsmHeader_VersionIsZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmHeader(0, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
                    "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        [TestMethod()]
        public void OsmHeader_VersionIsBelowZero_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act
            Action actual = () => new OsmHeader(-1, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
                    "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(actual);
        }

        //[TestMethod()]
        //public void OsmHeader_GeneratorIsNull_ThrowsArgumentNullException()
        //{
        //    // Arrange & Act
        //    Action actual = () => new OsmHeader(0.4, null, "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", 
        //        "http://opendatacommons.org/licenses/odbl/1-0/");

        //    // Assert
        //    Assert.ThrowsException<ArgumentNullException>(actual);
        //}

        //[TestMethod()]
        //public void OsmHeader_CopyrightIsNull_ThrowsArgumentNullException()
        //{
        //    // Arrange & Act
        //    Action actual = () => new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
        //           null, "http://www.openstreetmap.org/copyright", "http://opendatacommons.org/licenses/odbl/1-0/");

        //    // Assert
        //    Assert.ThrowsException<ArgumentNullException>(actual);
        //}

        //[TestMethod()]
        //public void OsmHeader_AttributionIsNull_ThrowsArgumentNullException()
        //{
        //    // Arrange & Act
        //    Action actual = () => new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
        //           "OpenStreetMap and contributors", null, "http://opendatacommons.org/licenses/odbl/1-0/");

        //    // Assert
        //    Assert.ThrowsException<ArgumentNullException>(actual);
        //}

        //[TestMethod()]
        //public void OsmHeader_LicenseIsNull_ThrowsArgumentNullException()
        //{
        //    // Arrange & Act
        //    Action actual = () => new OsmHeader(0.4, "openstreetmap-cgimap 2.0.1 (3448783 spike-06.openstreetmap.org)",
        //           "OpenStreetMap and contributors", "http://www.openstreetmap.org/copyright", null);

        //    // Assert
        //    Assert.ThrowsException<ArgumentNullException>(actual);
        //}
    }
}