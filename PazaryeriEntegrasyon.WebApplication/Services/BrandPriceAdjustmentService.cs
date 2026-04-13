using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class BrandPriceAdjustmentService : IBrandPriceAdjustmentService
    {
        private readonly IRepository<BrandPriceAdjustment> _repository;

        public BrandPriceAdjustmentService(IRepository<BrandPriceAdjustment> repository)
        {
            _repository = repository;
        }

        public BrandPriceAdjustment GetBrandPriceAdjustment(Marketplace marketplace, int brandId)
        {
            return _repository.Table.SingleOrDefault(o => o.Marketplace == marketplace && o.BrandId == brandId);
        }

        public void Insert(BrandPriceAdjustment brandPriceAdjustment)
        {
            if (brandPriceAdjustment == null)
                throw new ArgumentNullException();

            _repository.Insert(brandPriceAdjustment);
        }

        public void Insert(List<BrandPriceAdjustment> brandPriceAdjustments)
        {
            _repository.Insert(brandPriceAdjustments);
        }


        public void Update(BrandPriceAdjustment brandPriceAdjustment)
        {
            if (brandPriceAdjustment == null)
                throw new ArgumentNullException();

            _repository.Update(brandPriceAdjustment);
        }
    }
}
