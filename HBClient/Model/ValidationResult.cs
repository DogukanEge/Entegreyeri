using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class ValidationResult
    {

        [DataMember(Name = "attributeName")]
        public string AttributeName { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }
    }
}
