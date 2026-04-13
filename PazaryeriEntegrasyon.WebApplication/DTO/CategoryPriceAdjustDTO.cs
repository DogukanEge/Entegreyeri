using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class CategoryPriceAdjustDTO
    {
        public int CategoryId { get; set; }

        public int AdjustPercentage { get; set; }

        public int Marketplace { get; set; }
    }
}
