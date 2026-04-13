using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class ProductDetailsVM
    {
        public Product Product { get; set; }

        public List<Category> Categories { get; set; }

        public List<CategoryPriceAdjustment> CategoryPriceAdjustments { get; set; }
    }
}
