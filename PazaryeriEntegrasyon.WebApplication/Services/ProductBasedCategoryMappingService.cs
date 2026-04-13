using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class ProductBasedCategoryMappingService : IProductBasedCategoryMappingService
    {
        private readonly IRepository<ProductBasedCategoryMapping> _productBasedCategoryMappingRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IPublishedProductService _publishedProductService;
        public ProductBasedCategoryMappingService(IRepository<ProductBasedCategoryMapping> productBasedCategoryMappingRepository,
                                                  IPublishedProductService publishedProductService,
                                                  IRepository<Product> productRepository)
        {
            _productBasedCategoryMappingRepository = productBasedCategoryMappingRepository;
            _publishedProductService = publishedProductService;
            _productRepository = productRepository;
        }

        public ProductBasedCategoryMapping GetMappingById(int id)
        {
            return _productBasedCategoryMappingRepository.Table.Where(o => o.Id == id).SingleOrDefault();
        }

        public IQueryable<ProductBasedCategoryMapping> GetMappingsForMarketplace(Marketplace marketplace)
        {
            return _productBasedCategoryMappingRepository.Table.Where(o => o.Marketplace == (int)marketplace);
        }

        public IQueryable<Product> GetNonMappedNonPublishedProductsForMarketplace(Marketplace marketplace, bool includePublishedProducts = false)
        {
            if(includePublishedProducts)
                return _productRepository.TableNoTracking.Where(o => !o.ProductBasedCategoryMappings.Select(m => m.Marketplace).Contains((int)marketplace));

            return _publishedProductService.GetNonPublishedProductsForMarketplaceQueryable(marketplace).Where(o => !o.ProductBasedCategoryMappings.Select(p => p.Marketplace == (int)marketplace).Any());

        }

        public ProductBasedCategoryMapping GetProductBasedCategoryMapping(int productId, Marketplace marketplace)
        {
            return _productBasedCategoryMappingRepository.Table.Where(o => o.Marketplace == (int)marketplace && o.ProductId == productId).SingleOrDefault();
        }

        public void Insert(ProductBasedCategoryMapping productBasedCategoryMapping)
        {
            if (productBasedCategoryMapping == null)
                throw new ArgumentNullException();

            _productBasedCategoryMappingRepository.Insert(productBasedCategoryMapping);
        }

        public bool MappingExistsForMarketplace(int productId, Marketplace marketplace)
        {
            return _productBasedCategoryMappingRepository.TableNoTracking.Where(o => o.ProductId == productId && o.Marketplace == (int)marketplace).Any();
        }

        public void Remove(ProductBasedCategoryMapping productBasedCategoryMapping)
        {
            if (productBasedCategoryMapping == null)
                throw new ArgumentNullException();

            _productBasedCategoryMappingRepository.Delete(productBasedCategoryMapping);
        }
    }
}
