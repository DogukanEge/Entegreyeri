using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace HBClient.Model
{
	[XmlRoot(ElementName = "Result")]
	public class BuyBoxResponse
	{
		[XmlElement(ElementName = "Variants")]
		public Variants Variants { get; set; }
	}


	[XmlRoot(ElementName = "BuyboxOrders")]
	public class BuyboxOrders
	{
		[XmlElement(ElementName = "BuyboxOrder")]
		public BuyboxOrder BuyboxOrder { get; set; }
	}

	[XmlRoot(ElementName = "BuyboxOrder")]
	public class BuyboxOrder
	{
		[XmlElement(ElementName = "Rank")]
		public string Rank { get; set; }
		[XmlElement(ElementName = "MerchantName")]
		public string MerchantName { get; set; }
		[XmlElement(ElementName = "Price")]
		public string Price { get; set; }
		[XmlElement(ElementName = "DispatchTime")]
		public string DispatchTime { get; set; }
		[XmlElement(ElementName = "MerchantRating")]
		public string MerchantRating { get; set; }
	}
	[XmlRoot(ElementName = "Variant")]
	public class Variant
	{
		[XmlElement(ElementName = "Sku")]
		public string Sku { get; set; }
		[XmlElement(ElementName = "BuyboxOrders")]
		public BuyboxOrders BuyboxOrders { get; set; }
	}

	[XmlRoot(ElementName = "Variants")]
	public class Variants
	{
		[XmlElement(ElementName = "Variant")]
		public Variant Variant { get; set; }
	}


}
