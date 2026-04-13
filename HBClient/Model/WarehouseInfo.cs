using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class WarehouseInfo
    {

        [DataMember(Name = "shippingAddressLabel")]
        public string ShippingAddressLabel { get; set; }

        [DataMember(Name = "shippingModel")]
        public string ShippingModel { get; set; }

    }
}
