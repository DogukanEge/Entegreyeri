using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class BrandPriceAdjustmentDTO
    {
        public List<Marketplace> Marketplaces { get; set; }

        public int AdjustmentPercentage { get; set; }

        public int BrandId { get; set; }

        public PriceAdjustmentType PriceAdjustmentType { get; set; }

    }
}
