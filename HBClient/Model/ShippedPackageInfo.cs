using System;
using System.Runtime.Serialization;

namespace HBClient.Model
{
    [DataContract]
    public class ShippedPackageInfo
    {
        [DataMember(Name = "orderNumber")]
        public string OrderNumber { get; set; }

        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "packageNumber")]
        public string PackageNumber { get; set; }

        [DataMember(Name = "barcode")]
        public string Barcode { get; set; }

        [DataMember(Name = "merchantId")]
        public string MerchantId { get; set; }

        [DataMember(Name = "shippedDate")]
        public DateTime? ShippedDate { get; set; }
    }
}
