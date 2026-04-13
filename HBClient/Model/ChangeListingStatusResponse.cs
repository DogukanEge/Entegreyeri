using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class ChangeListingStatusResponse
    {

        [DataMember(Name = "statusCode")]
        public int StatusCode { get; set; }

        public bool Successful { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "defaultMessage")]
        public object DefaultMessage { get; set; }

        [DataMember(Name = "correlationId")]
        public string CorrelationId { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }
    }
}
