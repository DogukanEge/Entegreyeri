using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace HBClient.Model
{
    [XmlRoot(ElementName = "Result")]
    public class ListingUpdateResultResponse
    {
        public ListingUpdateResultResponse()
        {
            Errors = new Errors();
        }

        [XmlElement(ElementName = "Id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "Status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "Processed")]
        public string Processed { get; set; }
        [XmlElement(ElementName = "Total")]
        public string Total { get; set; }
        [XmlElement(ElementName = "Errors")]
        public Errors Errors { get; set; }
    }

    [XmlRoot(ElementName = "Errors")]
    public class ErrorsMessage
    {
        [XmlElement(ElementName = "string")]
        public string Message { get; set; }
    }

    [XmlRoot(ElementName = "Errors")]
    public class Errors
    {
        public Errors()
        {
            Error = new List<Error>();
        }

        [XmlElement(ElementName = "Error", IsNullable = true)]
        public List<Error> Error { get; set; }
    }


    [XmlRoot(ElementName = "Error")]
    public class Error
    {
        [XmlElement(ElementName = "ElementNo")]
        public string ElementNo { get; set; }
        [XmlElement(ElementName = "HepsiburadaSku")]
        public string HepsiburadaSku { get; set; }
        [XmlElement(ElementName = "MerchantSku")]
        public string MerchantSku { get; set; }
        [XmlElement(ElementName = "Errors")]
        public ErrorsMessage Errors { get; set; }
    }
}
