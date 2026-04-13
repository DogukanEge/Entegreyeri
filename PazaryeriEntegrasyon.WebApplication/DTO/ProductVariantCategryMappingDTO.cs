using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class ProductVariantCategryMappingDTO
    {
        public int ProductVariantId { get; set; }

        public int Marketplace { get; set; }

        public int MarketplaceCategoryId { get; set; }

        public string MarketplaceCategoryName { get; set; }

        public string ProductVariantBarcode { get; set; }

        public string PairGuid { get; set; }
    }
}
