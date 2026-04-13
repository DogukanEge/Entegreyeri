using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class PriceAdjustmentService : IPriceAdjustmentService
    {
        private readonly IRepository<CategoryPriceAdjustment> _priceAdjustmentRepository;
        private readonly IRepository<MarketplaceProductPrice> _marketplaceProductPriceRepository;

        public PriceAdjustmentService(IRepository<CategoryPriceAdjustment> priceAdjustmentRepository,
                                      IRepository<MarketplaceProductPrice> marketplaceProductPriceRepository)
        {
            _priceAdjustmentRepository = priceAdjustmentRepository;
            _marketplaceProductPriceRepository = marketplaceProductPriceRepository;
        }


        public CategoryPriceAdjustment GetPriceAdjustmentForCategoryId(int categoryId, Marketplace marketplace)
        {
            return _priceAdjustmentRepository.Table.Where(o => o.CategoryId == categoryId && o.Marketplace == (int)marketplace).FirstOrDefault();
        }


        public List<CategoryPriceAdjustment> GetCategoryPriceAdjustment(Marketplace marketplace)
        {
            return _priceAdjustmentRepository.Table.Where(o => o.Marketplace == (int)marketplace).ToList();
        }

        public void InsertCategoryPriceAdjustment(CategoryPriceAdjustment hepsiburadaPriceAdjustment)
        {
            _priceAdjustmentRepository.Insert(hepsiburadaPriceAdjustment);
        }


        public void UpdateCategoryPriceAdjustment(CategoryPriceAdjustment hepsiburadaPriceAdjustment)
        {
            _priceAdjustmentRepository.Update(hepsiburadaPriceAdjustment);
        }

        public MarketplaceProductPrice GetMarketplaceProductPriceForMarketplace(int productVariantId, Marketplace marketplace)
        {
            return _marketplaceProductPriceRepository.Table.Where(o => o.ProductVariantId == productVariantId && (int)marketplace == o.Marketplace).SingleOrDefault();
        }

        public void InsertMarketplaceProductPrice(MarketplaceProductPrice marketplaceProductPrice)
        {
            _marketplaceProductPriceRepository.Insert(marketplaceProductPrice);
        }

        public void UpdateMarketplaceProductPrice(MarketplaceProductPrice marketplaceProductPrice)
        {
            _marketplaceProductPriceRepository.Update(marketplaceProductPrice);
        }

        public IQueryable<MarketplaceProductPrice> GetAllProductPriceAdjustments()
        {
            return _marketplaceProductPriceRepository.Table;
        }

        public void RemoveMarketplaceProductPrice(MarketplaceProductPrice marketplaceProductPrice)
        {
            _marketplaceProductPriceRepository.Delete(marketplaceProductPrice);
        }

        public MarketplaceProductPrice GetMarketplaceProductPriceForMarketplaceById(int mappingId)
        {
            return _marketplaceProductPriceRepository.Table.Where(o => o.Id == mappingId).FirstOrDefault();
        }

        public void InsertMarketplaceProductPrice(List<MarketplaceProductPrice> marketplaceProductPrice)
        {
            _marketplaceProductPriceRepository.Insert(marketplaceProductPrice);
        }

        public void UpdateMarketplaceProductPrice(List<MarketplaceProductPrice> marketplaceProductPrice)
        {
            _marketplaceProductPriceRepository.Update(marketplaceProductPrice);
        }

        public IQueryable<CategoryPriceAdjustment> GetAllCategoryPriceAdjustments()
        {
            return _priceAdjustmentRepository.Table;
        }

        public List<MarketplaceProductPrice> GetProductPriceAdjustmentsForProductVariant(int productVariantId)
        {
            return _marketplaceProductPriceRepository.Table.Where(o => o.ProductVariantId == productVariantId).ToList();
        }

        public List<MarketplaceProductPrice> GetProductPriceAdjustmentsForProductVariants(List<int> productVariantIds)
        {
            return _marketplaceProductPriceRepository.Table.Where(o => productVariantIds.Contains(o.ProductVariantId)).ToList();
        }

        public void DeleteCategoryPriceAdjustment(CategoryPriceAdjustment priceAdjustment)
        {
            if (priceAdjustment == null)
                throw new ArgumentNullException();

            _priceAdjustmentRepository.Delete(priceAdjustment);
        }
    }
}
