using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO
{
    public class SaveTrendyolAttributeMappingDTO
    {
        public virtual Product Product { get; set; }

        public int ProductId { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }

        public long AttributeId { get; set; }

        public string AttributeName { get; set; }

        /// <summary>
        /// CustomValue değerlerde burası null olabiliyor sanırım?
        /// </summary>
        public long? AttributeValueId { get; set; }

        public string AttributeValueName { get; set; }

        public string CustomValue { get; set; }

        public string ProductBarcode { get; set; }

        public string PairGuid { get; set; }

        public bool? ForcePublish { get; set; }
    }
}
