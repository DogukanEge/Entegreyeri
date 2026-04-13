using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class Customer
    {

        [DataMember(Name = "customerId")]
        public string CustomerId { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }
}
