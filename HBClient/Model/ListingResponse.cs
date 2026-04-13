/* 
 Licensed under the Apache License, Version 2.0

 http://www.apache.org/licenses/LICENSE-2.0
 */
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace HBClient.Model
{
	[XmlRoot(ElementName = "DeactivationReasons")]
	public class DeactivationReasons
	{
		[XmlElement(ElementName = "DeactivationReason")]
		public List<string> DeactivationReason { get; set; }
	}

	[XmlRoot(ElementName = "Listing")]
	public class Listing
	{
		[XmlElement(ElementName = "UniqueIdentifier")]
		public string UniqueIdentifier { get; set; }
		[XmlElement(ElementName = "HepsiburadaSku")]
		public string HepsiburadaSku { get; set; }
		[XmlElement(ElementName = "MerchantSku")]
		public string MerchantSku { get; set; }
		[XmlElement(ElementName = "Price")]
		public string Price { get; set; }
		[XmlElement(ElementName = "AvailableStock")]
		public string AvailableStock { get; set; }
		[XmlElement(ElementName = "DispatchTime")]
		public string DispatchTime { get; set; }
		[XmlElement(ElementName = "CargoCompany1")]
		public string CargoCompany1 { get; set; }
		[XmlElement(ElementName = "CargoCompany2")]
		public string CargoCompany2 { get; set; }
		[XmlElement(ElementName = "CargoCompany3")]
		public string CargoCompany3 { get; set; }
		[XmlElement(ElementName = "ShippingAddressLabel")]
		public string ShippingAddressLabel { get; set; }
		[XmlElement(ElementName = "ClaimAddressLabel")]
		public string ClaimAddressLabel { get; set; }
		[XmlElement(ElementName = "MaximumPurchasableQuantity")]
		public string MaximumPurchasableQuantity { get; set; }
		[XmlElement(ElementName = "MinimumPurchasableQuantity")]
		public string MinimumPurchasableQuantity { get; set; }
		[XmlElement(ElementName = "Pricings")]
		public string Pricings { get; set; }
		[XmlElement(ElementName = "IsSalable")]
		public string IsSalable { get; set; }
		[XmlElement(ElementName = "DeactivationReasons")]
		public DeactivationReasons DeactivationReasons { get; set; }
		[XmlElement(ElementName = "IsSuspended")]
		public string IsSuspended { get; set; }
		[XmlElement(ElementName = "IsLocked")]
		public string IsLocked { get; set; }
		[XmlElement(ElementName = "LockReasons")]
		public string LockReasons { get; set; }
		[XmlElement(ElementName = "IsFrozen")]
		public string IsFrozen { get; set; }
		[XmlElement(ElementName = "CommissionRate")]
		public string CommissionRate { get; set; }
		[XmlElement(ElementName = "BuyboxOrder")]
		public int? BuyboxOrder { get; set; }
		[XmlElement(ElementName = "CustomizableProperties")]
		public CustomizableProperties CustomizableProperties { get; set; }
	}

	[XmlRoot(ElementName = "CustomizableProperty")]
	public class CustomizableProperty
	{
		[XmlElement(ElementName = "DisplayName")]
		public string DisplayName { get; set; }
		[XmlElement(ElementName = "DisplayLength")]
		public string DisplayLength { get; set; }
		[XmlElement(ElementName = "DisplayDescription")]
		public string DisplayDescription { get; set; }
	}

	[XmlRoot(ElementName = "CustomizableProperties")]
	public class CustomizableProperties
	{
		[XmlElement(ElementName = "CustomizableProperty")]
		public CustomizableProperty CustomizableProperty { get; set; }
	}

	[XmlRoot(ElementName = "Listings")]
	public class Listings
	{
		[XmlElement(ElementName = "Listing")]
		public List<Listing> Listing { get; set; }
	}

	[XmlRoot(ElementName = "Result")]
	public class ListingsResponse
	{
		[XmlElement(ElementName = "TotalCount")]
		public string TotalCount { get; set; }
		[XmlElement(ElementName = "Limit")]
		public string Limit { get; set; }
		[XmlElement(ElementName = "Offset")]
		public string Offset { get; set; }
		[XmlElement(ElementName = "Listings")]
		public Listings Listings { get; set; }
	}

}
