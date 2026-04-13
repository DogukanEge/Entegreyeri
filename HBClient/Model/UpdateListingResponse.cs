using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace HBClient.Model
{
    [XmlRoot(ElementName = "Result")]
    public class UpdateListingResponse
    {
        [XmlElement(ElementName = "Id")]
        public string Id { get; set; }
    }
}
