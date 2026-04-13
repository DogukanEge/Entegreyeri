using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels
{
    public class TrendyolAttributePairingsVM
    {
        public PazaryeriEntegrasyon.WebApplication.Models.Product Product { get; set; }

        public CategoryDTO CategoryDTO { get; set; }

        public TrendyolCategoryMapping TrendyolCategoryMapping { get; set; }
    }
}
