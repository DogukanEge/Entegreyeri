using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IBrandPriceAdjustmentService
    {
        void Insert(BrandPriceAdjustment brandPriceAdjustment);

        void Insert(List<BrandPriceAdjustment> brandPriceAdjustments);

        BrandPriceAdjustment GetBrandPriceAdjustment(Marketplace marketplace, int brandId);

        void Update(BrandPriceAdjustment brandPriceAdjustment);
    }
}
