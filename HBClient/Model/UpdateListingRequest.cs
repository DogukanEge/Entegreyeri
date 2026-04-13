using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace HBClient.Model
{
	[XmlRoot(ElementName = "listings")]
	public class UpdateListingRequest
	{
		[XmlElement(ElementName = "listing")]
		public List<UpdateListing> Listing { get; set; }
	}

	[XmlRoot(ElementName = "listing")]
	public class UpdateListing
	{

		/// <summary>
		/// Listinglerin Hepsiburada tarafındaki uniqueId değeridir.
		/// </summary>
		[XmlElement(ElementName = "HepsiburadaSku")]
		public string HepsiburadaSku { get; set; }

		/// <summary>
		/// Listinglerin Merchantlar tarafındaki uniqueId değeridir.
		/// </summary>
		[XmlElement(ElementName = "MerchantSku")]
		public string MerchantSku { get; set; }

		/// <summary>
		/// Listingin Hepsiburada.com üzerinde görünen adıdır.
		/// </summary>
		[XmlElement(ElementName = "ProductName")]
		public string ProductName { get; set; }

		[XmlElement(ElementName = "Price")]
		public string Price { get; set; }

		[XmlElement(ElementName = "AvailableStock")]
		public string AvailableStock { get; set; }

		/// <summary>
		/// Listingin kargoya veriliş süresidir.
		/// </summary>
		[XmlElement(ElementName = "DispatchTime")]
		public string DispatchTime { get; set; }

		/// <summary>
		/// Listingin bir kişi tarafından alınabilecek maximum adetidir.
		/// </summary>
		[XmlElement(ElementName = "MaximumPurchasableQuantity")]
		public string MaximumPurchasableQuantity { get; set; }

		[XmlElement(ElementName = "CargoCompany1")]
		public string CargoCompany1 { get; set; }

		[XmlElement(ElementName = "CargoCompany2")]
		public string CargoCompany2 { get; set; }

		[XmlElement(ElementName = "CargoCompany3")]
		public string CargoCompany3 { get; set; }
	}


}
