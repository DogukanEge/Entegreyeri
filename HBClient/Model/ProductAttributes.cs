using HBClient.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class ProductAttributes
    {

        [DataMember(Name = "merchantSku")]
        public string MerchantSku { get; set; }

        [DataMember(Name = "VaryantGroupID")]
        public string VaryantGroupID { get; set; }

        [DataMember(Name = "Barcode")]
        public string Barcode { get; set; }

        [DataMember(Name = "UrunAdi")]
        public string UrunAdi { get; set; }

        [DataMember(Name = "UrunAciklamasi")]
        public string UrunAciklamasi { get; set; }

        [DataMember(Name = "Marka")]
        public string Marka { get; set; }

        [DataMember(Name = "GarantiSuresi")]
        public int GarantiSuresi { get; set; }

        [DataMember(Name = "kg")]
        public string Kg { get; set; }

        [DataMember(Name = "tax_vat_rate")]
        public string TaxVatRate { get; set; }

        [DataMember(Name = "Image1")]
        public string Image1 { get; set; }

        [DataMember(Name = "Image2")]
        public string Image2 { get; set; }

        [DataMember(Name = "Image3")]
        public string Image3 { get; set; }

        [DataMember(Name = "Image4")]
        public string Image4 { get; set; }

        [DataMember(Name = "Image5")]
        public string Image5 { get; set; }

        [JsonConverter(typeof(ProductAttributeConverter))]
        [DataMember()]
        public List<AttributeNameValues> AttributesAndValues {get; set; }

    }

    public class AttributeNameValues
    {
        public string AttributeKey { get; set; }

        public List<string> AttributeValue { get; set; }
    }

}
