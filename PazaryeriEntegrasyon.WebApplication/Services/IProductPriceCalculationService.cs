using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IProductPriceCalculationService
    {
        ProductPriceCalculation CalculatePriceForMarketplace(ProductVariant productVariant, Marketplace marketplace);
    }
}
