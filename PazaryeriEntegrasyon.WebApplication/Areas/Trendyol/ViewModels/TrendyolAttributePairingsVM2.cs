using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels
{
    public class TrendyolAttributePairingsVM2
    {
        public PazaryeriEntegrasyon.WebApplication.Models.ProductVariant ProductVariant { get; set; }

        public CategoryDTO CategoryDTO { get; set; }

        public TrendyolCategoryMapping TrendyolCategoryMapping { get; set; }

        public bool HasProcessedAttributes { get; set; }
    }
}
