using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class ProductVariantDetailsVM
    {
        public ProductVariant ProductVariant { get; set; }

        public List<MarketplaceProductPrice> MarketplaceProductPrices { get; set; }
    }
}
