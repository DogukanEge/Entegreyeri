using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class MarketplaceProcutPriceDTO : MarketplaceProductPrice
    {
        public bool SameAdjustmentForVariants { get; set; }
    }
}
