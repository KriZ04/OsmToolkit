using Microsoft.VisualStudio.TestTools.UnitTesting;
using OsmToolkit.Models.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Models.Factories.Tests
{
    [TestClass()]
    public class XmlOsmEntityFactoryTests
    {
        private User GetTestUser() => new User(1, "username");

        [TestMethod()]
        public void XmlOsmEntityFactoryTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void CreateNode_ValidArgumentsWithTags_ReturnsNodeInstance()
        {
            XmlOsmEntityFactory factory = new XmlOsmEntityFactory();
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "amenity", "restaurant" } };

            var actual = factory.CreateNode(1, true, 1, 1, DateTime.UtcNow, user, tags, 0, 0);

            Assert.IsTrue(actual is Node);
        }

        [TestMethod()]
        public void CreateNode_ValidArgumentsWithoutTags_ReturnsNodeInstance()
        {
            XmlOsmEntityFactory factory = new XmlOsmEntityFactory();
            User user = GetTestUser();

            var actual = factory.CreateNode(1, true, 1, 1, DateTime.UtcNow, user, 0, 0);

            Assert.IsTrue(actual is Node);
        }

        [TestMethod()]
        public void CreateWay_ValidArgumentsWithTags_ReturnsWayInstance()
        {
            XmlOsmEntityFactory factory = new XmlOsmEntityFactory();
            User user = GetTestUser();
            var tags = new Dictionary<string, string> { { "road", "highway" } };
            List<Node> nodes = new List<Node>();
            nodes.Add(new Node(1, true, 1, 1, DateTime.Now, user, 0, 0));
            nodes.Add(new Node(2, true, 1, 1, DateTime.Now, user, 10, -10));

            var actual = factory.CreateWay(1, true, 1, 1, DateTime.UtcNow, user, tags, nodes);

            Assert.IsTrue(actual is Way);
        }

        [TestMethod()]
        public void CreateWay_ValidArgumentsWithoutTags_ReturnsWayInstance()
        {
            XmlOsmEntityFactory factory = new XmlOsmEntityFactory();
            User user = GetTestUser();
            List<Node> nodes = new List<Node>();
            nodes.Add(new Node(1, true, 1, 1, DateTime.Now, user, 0, 0));
            nodes.Add(new Node(2, true, 1, 1, DateTime.Now, user, 10, -10));

            var actual = factory.CreateWay(1, true, 1, 1, DateTime.UtcNow, user, nodes);

            Assert.IsTrue(actual is Way);
        }

        [TestMethod()]
        public void CreateRelation_ValidArgumentsWithTags_ReturnsRelationInstance()
        {
            XmlOsmEntityFactory factory = new XmlOsmEntityFactory();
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
            XmlOsmEntityFactory factory = new XmlOsmEntityFactory();
            User user = GetTestUser();
            List<Member> members = new List<Member>();
            members.Add(new Member(Enums.ReferenceType.node, 1, "from"));

            var actual = factory.CreateRelation(1, true, 1, 1, DateTime.UtcNow, user, members);

            Assert.IsTrue(actual is Relation);
        }
    }
}