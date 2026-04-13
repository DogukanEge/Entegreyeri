using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class BrandPriceAdjustment : BaseEntity
    {
        public int BrandId { get; set; }

        public Brand Brand { get; set; }

        public int AdjustmentPercentage { get; set; }

        public PriceAdjustmentType PriceAdjustmentType { get; set; }

        public Marketplace Marketplace { get; set; }
    }
}
