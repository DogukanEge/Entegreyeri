using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class CategoryAttributeValueDTO
    {
        [DataMember(Name = "value")]
        public string Value { get; set; }
    }
}
