using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class ProductBasedCategoryDTO
    {
        public int ProductId { get; set; }

        public long MarketplaceCategoryId { get; set; }

        public string MarketplaceCategoryName { get; set; }

        public int Marketplace { get; set; }

        public string ProductSKU { get; set; }

        public string PairGuid { get; set; }
    }
}
