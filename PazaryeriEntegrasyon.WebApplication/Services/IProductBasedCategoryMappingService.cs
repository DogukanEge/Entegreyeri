using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IProductBasedCategoryMappingService
    {
        bool MappingExistsForMarketplace(int productId, Marketplace marketplace);

        void Remove(ProductBasedCategoryMapping productBasedCategoryMapping);

        void Insert(ProductBasedCategoryMapping productBasedCategoryMapping);

        ProductBasedCategoryMapping GetProductBasedCategoryMapping(int productId, Marketplace marketplace);

        ProductBasedCategoryMapping GetMappingById(int id);

        IQueryable<ProductBasedCategoryMapping> GetMappingsForMarketplace(Marketplace marketplace);

        IQueryable<Product> GetNonMappedNonPublishedProductsForMarketplace(Marketplace marketplace, bool includePublishedProducts = false);
    }
}
