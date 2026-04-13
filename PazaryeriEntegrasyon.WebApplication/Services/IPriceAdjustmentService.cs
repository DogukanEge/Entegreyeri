using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System.Collections.Generic;
using System.Linq;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IPriceAdjustmentService
    {
        #region CategoryPriceAdjust
        CategoryPriceAdjustment GetPriceAdjustmentForCategoryId(int categoryId, Marketplace marketplace);

        IQueryable<CategoryPriceAdjustment> GetAllCategoryPriceAdjustments();

        List<CategoryPriceAdjustment> GetCategoryPriceAdjustment(Marketplace marketplace);

        void InsertCategoryPriceAdjustment(CategoryPriceAdjustment priceAdjustment);

        void UpdateCategoryPriceAdjustment(CategoryPriceAdjustment priceAdjustment);

        void DeleteCategoryPriceAdjustment(CategoryPriceAdjustment priceAdjustment);
        #endregion

        #region ProductPriceAdjust
        MarketplaceProductPrice GetMarketplaceProductPriceForMarketplace(int productVariantId, Marketplace marketplace);

        MarketplaceProductPrice GetMarketplaceProductPriceForMarketplaceById(int mappingId);

        void InsertMarketplaceProductPrice(MarketplaceProductPrice marketplaceProductPrice);

        void InsertMarketplaceProductPrice(List<MarketplaceProductPrice> marketplaceProductPrice);

        void UpdateMarketplaceProductPrice(MarketplaceProductPrice marketplaceProductPrice);

        void UpdateMarketplaceProductPrice(List<MarketplaceProductPrice> marketplaceProductPrice);

        IQueryable<MarketplaceProductPrice> GetAllProductPriceAdjustments();

        void RemoveMarketplaceProductPrice(MarketplaceProductPrice marketplaceProductPrice);

        List<MarketplaceProductPrice> GetProductPriceAdjustmentsForProductVariant(int productVariantId);

        List<MarketplaceProductPrice> GetProductPriceAdjustmentsForProductVariants(List<int> productVariantIds);


        #endregion
    }
}