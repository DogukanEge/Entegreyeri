using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class MertchantProductStatusResponse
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
        public IList<MerchantProductStatus> Data { get; set; }
    }

    [DataContract]
    public class MerchantProductStatus
    {

        [DataMember(Name = "merchant")]
        public string Merchant { get; set; }

        [DataMember(Name = "skuStatusList")]
        public IList<SkuStatusList> SkuStatusList { get; set; }
    }

    [DataContract]
    public class SkuStatusList
    {

        [DataMember(Name = "merchantSku")]
        public string MerchantSku { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }
    }


}
