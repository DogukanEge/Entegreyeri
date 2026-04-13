using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class HbDiscount
    {

        [DataMember(Name = "totalPrice")]
        public PriceInfo TotalPrice { get; set; }

        [DataMember(Name = "unitPrice")]
        public PriceInfo UnitPrice { get; set; }
    }
}
