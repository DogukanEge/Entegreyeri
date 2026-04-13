using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class PriceInfo
    {

        [DataMember(Name = "currency")]
        public string Currency { get; set; }

        [DataMember(Name = "amount")]
        public double Amount { get; set; }
    }
}
