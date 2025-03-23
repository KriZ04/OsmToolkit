using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsmToolkit.Serialization.Xml
{
    internal class OsmXmlSerializer : IOsmXmlSerializer
    {
        public string Serialize(OsmData data)
        {
            throw new NotImplementedException();
        }
        public void SerializeToFile(OsmData data, string path) 
        {
            throw new NotImplementedException();
        }
        public void Serialize(OsmData data, Stream stream)
        {
            throw new NotImplementedException();
        }
    }
}
