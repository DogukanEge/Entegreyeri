using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class MertchantProductStatusRequest
    {
        [DataMember(Name = "merchant")]
        public string Merchant { get; set; }

        [DataMember(Name = "merchantSkuList")]
        public IList<string> MerchantSkuList { get; set; }
    }
}
