using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class CategoryAttributeValues
    {
        public CategoryAttributeValues()
        {
            AttributeValues = new List<CategoryAttributeValueDTO>();
        }

        [DataMember(Name = "success")]
        public bool Success { get; set; }        
        
        [DataMember(Name = "first")]
        public bool First { get; set; }

        [DataMember(Name = "last")]
        public bool Last { get; set; }

        [DataMember(Name = "code")]
        public int Code { get; set; }

        [DataMember(Name = "version")]
        public int Version { get; set; }

        [DataMember(Name = "totalElements")]
        public int TotalElements { get; set; }

        [DataMember(Name = "totalPages")]
        public int TotalPages { get; set; }

        [DataMember(Name = "numberOfElements")]
        public int NumberOfElements { get; set; }

        [DataMember(Name = "message")]
        public object Message { get; set; }

        [DataMember(Name = "data")]
        public IList<CategoryAttributeValueDTO> AttributeValues { get; set; }
    }
}
