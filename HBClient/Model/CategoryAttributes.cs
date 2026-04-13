using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class CategoryAttributes
    {
        [DataMember(Name = "success")]
        public bool Success { get; set; }

        [DataMember(Name = "code")]
        public int Code { get; set; }

        [DataMember(Name = "version")]
        public int Version { get; set; }

        [DataMember(Name = "message")]
        public object Message { get; set; }

        [DataMember(Name = "data")]
        public CategoryAttributesDTO Data { get; set; }

    }
}
