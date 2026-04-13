using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class OrderInfo
    {


        [DataMember(Name = "dueDate")]
        public DateTime DueDate { get; set; }

        [DataMember(Name = "lastStatusUpdateDate")]
        public DateTime LastStatusUpdateDate { get; set; }

        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "sku")]
        public string Sku { get; set; }

        [DataMember(Name = "orderId")]
        public string OrderId { get; set; }

        [DataMember(Name = "orderNumber")]
        public string OrderNumber { get; set; }

        [DataMember(Name = "orderDate")]
        public DateTime OrderDate { get; set; }

        [DataMember(Name = "quantity")]
        public int Quantity { get; set; }

        [DataMember(Name = "merchantId")]
        public string MerchantId { get; set; }

        [DataMember(Name = "totalPrice")]
        public PriceInfo TotalPrice { get; set; }

        [DataMember(Name = "unitPrice")]
        public PriceInfo UnitPrice { get; set; }

        [DataMember(Name = "hbDiscount")]
        public HbDiscount HbDiscount { get; set; }

        [DataMember(Name = "vat")]
        public decimal Vat { get; set; }

        [DataMember(Name = "vatRate")]
        public int VatRate { get; set; }

        [DataMember(Name = "customerName")]
        public string CustomerName { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "shippingAddress")]
        public Address ShippingAddress { get; set; }

        [DataMember(Name = "invoice")]
        public Invoice Invoice { get; set; }

        [DataMember(Name = "sapNumber")]
        public string SapNumber { get; set; }

        [DataMember(Name = "dispatchTime")]
        public int DispatchTime { get; set; }

        [DataMember(Name = "commission")]
        public PriceInfo Commission { get; set; }

        [DataMember(Name = "paymentTermInDays")]
        public int PaymentTermInDays { get; set; }

        [DataMember(Name = "commissionType")]
        public int CommissionType { get; set; }

        [DataMember(Name = "cargoCompanyModel")]
        public CargoCompany CargoCompanyModel { get; set; }

        [DataMember(Name = "cargoCompany")]
        public string CargoCompany { get; set; }

        [DataMember(Name = "customizedText01")]
        public string CustomizedText01 { get; set; }

        [DataMember(Name = "customizedText02")]
        public string CustomizedText02 { get; set; }

        [DataMember(Name = "customizedText03")]
        public string CustomizedText03 { get; set; }

        [DataMember(Name = "customizedText04")]
        public string CustomizedText04 { get; set; }

        [DataMember(Name = "customizedTextX")]
        public string CustomizedTextX { get; set; }

        [DataMember(Name = "creditCardHolderName")]
        public object CreditCardHolderName { get; set; }

        [DataMember(Name = "isCustomized")]
        public bool IsCustomized { get; set; }

        [DataMember(Name = "canCreatePackage")]
        public bool CanCreatePackage { get; set; }

        [DataMember(Name = "isCancellable")]
        public bool IsCancellable { get; set; }

        [DataMember(Name = "isCancellableByHbAdmin")]
        public bool IsCancellableByHbAdmin { get; set; }

        [DataMember(Name = "deliveryType")]
        public string DeliveryType { get; set; }

        [DataMember(Name = "deliveryOptionId")]
        public int DeliveryOptionId { get; set; }

        [DataMember(Name = "slot")]
        public object Slot { get; set; }

        [DataMember(Name = "pickUpTime")]
        public object PickUpTime { get; set; }

        [DataMember(Name = "discountInfo")]
        public IList<object> DiscountInfo { get; set; }

        [DataMember(Name = "merchantSKU")]
        public string MerchantSKU { get; set; }

        [DataMember(Name = "purchasePrice")]
        public PriceInfo PurchasePrice { get; set; }

        [DataMember(Name = "warehouse")]
        public WarehouseInfo Warehouse { get; set; }










    }
}
