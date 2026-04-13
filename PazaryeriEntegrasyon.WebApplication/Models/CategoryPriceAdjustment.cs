using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class CategoryPriceAdjustment : BaseEntity
    {
        public Category Category { get; set; }

        public int CategoryId { get; set; }

        public int AdjustPercentage { get; set; }

        public int Marketplace { get; set; }
    }
}
