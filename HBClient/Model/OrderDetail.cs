using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class OrderDetail
    {

        [DataMember(Name = "orderId")]
        public string OrderId { get; set; }

        [DataMember(Name = "orderNumber")]
        public string OrderNumber { get; set; }

        [DataMember(Name = "paymentStatus")]
        public string PaymentStatus { get; set; }

        [DataMember(Name = "orderDate")]
        public DateTime OrderDate { get; set; }

        [DataMember(Name = "createdDate")]
        public DateTime CreatedDate { get; set; }

        [DataMember(Name = "customer")]
        public Customer Customer { get; set; }

        [DataMember(Name = "invoice")]
        public Invoice Invoice { get; set; }

        [DataMember(Name = "deliveryAddress")]
        public Address DeliveryAddress { get; set; }

        [DataMember(Name = "items")]
        public IList<OrderInfo> Items { get; set; }
    }
}
