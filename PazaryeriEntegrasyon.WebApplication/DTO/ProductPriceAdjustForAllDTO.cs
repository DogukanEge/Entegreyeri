using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class ProductPriceAdjustForAllDTO
    {
        public ProductPriceAdjustForAllDTO()
        {
            Marketplaces = new List<Marketplace>();
        }


        public List<Marketplace> Marketplaces { get; set; }

        public int? AdjustmentPercentage { get; set; }

        public double? SalePrice { get; set; }

        public double? ListPrice { get; set; }

        public bool SameAdjustmentForVariants { get; set; }

        public int ProductVariantId { get; set; }

    }
}
