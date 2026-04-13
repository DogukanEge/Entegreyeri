using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class Product
    {
        [DataMember(Name = "categoryId")]
        public long CategoryId { get; set; }

        [DataMember(Name = "merchant")]
        public string Merchant { get; set; }

        [DataMember(Name = "attributes")]
        public ProductAttributes Attributes { get; set; }

    }
}
