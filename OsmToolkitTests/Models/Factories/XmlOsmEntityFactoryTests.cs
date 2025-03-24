using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace OsmToolkit.Models.Factories.Tests
{
    [TestClass()]
    public class XmlOsmEntityFactoryTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void CreateNode_ValidArgumentsWithTags_ReturnsNodeInstance()
        {
            DefaultOsmEntityFactory factory = new DefaultOsmEntityFactory();
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };

            var actual = factory.CreateNode(1, true, 1, 1, DateTime.UtcNow, user, tags, 0, 0);

            Assert.IsTrue(actual is Node);
        }

        [TestMethod()]
        public void CreateNode_ValidArgumentsWithoutTags_ReturnsNodeInstance()
        {
            DefaultOsmEntityFactory factory = new DefaultOsmEntityFactory();
            User user = GetTestUser();

            var actual = factory.CreateNode(1, true, 1, 1, DateTime.UtcNow, user, 0, 0);

            Assert.IsTrue(actual is Node);
        }

        [TestMethod()]
        public void CreateWay_ValidArgumentsWithTags_ReturnsWayInstance()
        {
            DefaultOsmEntityFactory factory = new DefaultOsmEntityFactory();
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "road", "highway" } };
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(1);
            nodeIdReferences.Add(2);

            var actual = factory.CreateWay(1, true, 1, 1, DateTime.UtcNow, user, tags, nodeIdReferences);

            Assert.IsTrue(actual is Way);
        }

        [TestMethod()]
        public void CreateWay_ValidArgumentsWithoutTags_ReturnsWayInstance()
        {
            DefaultOsmEntityFactory factory = new DefaultOsmEntityFactory();
            User user = GetTestUser();
            List<long> nodeIdReferences = new List<long>();
            nodeIdReferences.Add(1);
            nodeIdReferences.Add(2);

            var actual = factory.CreateWay(1, true, 1, 1, DateTime.UtcNow, user, nodeIdReferences);

            Assert.IsTrue(actual is Way);
        }

        [TestMethod()]
        public void CreateRelation_ValidArgumentsWithTags_ReturnsRelationInstance()
        {
            DefaultOsmEntityFactory factory = new DefaultOsmEntityFactory();
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };
            List<Member> members = new List<Member>();
            members.Add(new Member(Enums.ReferenceType.node, 1, "from"));

            var actual = factory.CreateRelation(1, true, 1, 1, DateTime.UtcNow, user, tags, members);

            Assert.IsTrue(actual is Relation);
        }

        [TestMethod()]
        public void CreateRelation_ValidArgumentsWithoutTags_ReturnsRelationInstance()
        {
            DefaultOsmEntityFactory factory = new DefaultOsmEntityFactory();
            User user = GetTestUser();
            List<Member> members = new List<Member>();
            members.Add(new Member(Enums.ReferenceType.node, 1, "from"));

            var actual = factory.CreateRelation(1, true, 1, 1, DateTime.UtcNow, user, members);

            Assert.IsTrue(actual is Relation);
        }
    }
}