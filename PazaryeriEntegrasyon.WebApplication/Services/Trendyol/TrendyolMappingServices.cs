using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolMappingServices : ITrendyolMappingServices
    {
        private IRepository<TrendyolBrandMapping> _brandMappingRepository;
        private IRepository<TrendyolCategoryMapping> _categoryMappingRepository;
        private IRepository<TrendyolAttributeMapping> _attributeMappingRepository;
        private IRepository<Product> _productRepository;

        public TrendyolMappingServices(IRepository<TrendyolBrandMapping> brandMappingRepository,
            IRepository<TrendyolCategoryMapping> categoryMappingRepository,
            IRepository<TrendyolAttributeMapping> attributeMappingRepository,
            IRepository<Product> productRepository)
        {
            _brandMappingRepository = brandMappingRepository;
            _categoryMappingRepository = categoryMappingRepository;
            _attributeMappingRepository = attributeMappingRepository;
            _productRepository = productRepository;
        }

        #region Category
        public List<TrendyolCategoryMapping> GetAllCategoryMappings()
        {
            return _categoryMappingRepository.Table.Include(c => c.Category).ToList();
        }

        public void InsertCategoryMapping(List<TrendyolCategoryMapping> mappings)
        {
            _categoryMappingRepository.Insert(mappings);
        }

        public IQueryable<TrendyolCategoryMapping> GetAllCategoryMappingsAsIQuerable()
        {
            return _categoryMappingRepository.Table;
        }


        public TrendyolCategoryMapping GetCategoryMappingForProduct(int productId)
        {
            return _categoryMappingRepository.Table.Where(o => o.CategoryId == _productRepository.TableNoTracking.Where(q => q.Id == productId).Select(q => q.CategoryId).FirstOrDefault()).FirstOrDefault();
        }


        public List<TrendyolCategoryMapping> GetPagedCategoryMapping(string search, int page, int pageSize, out int totalCount)
        {
            pageSize = pageSize < 0 ? 1 : pageSize;
            page = page < 0 ? 1 : page;

            var data = _categoryMappingRepository.Table;

            if (!string.IsNullOrWhiteSpace(search))
                data = data.Where(o => o.Category.KorgunKod == search || o.Category.Name.Contains(search));

            totalCount = data.Count();
            return data.Skip((page - 1) * pageSize).Take(pageSize).Include(o => o.Category).ToList();
        }

        public void RemoveCategoryMapping(int mappingId)
        {
            _categoryMappingRepository.Delete(_categoryMappingRepository.Table.Where(o => o.Id == mappingId));
        }
        #endregion Category

        #region Brand
        public void InsertBrandMapping(List<TrendyolBrandMapping> mappings)
        {
            _brandMappingRepository.Insert(mappings);
        }

        public IQueryable<TrendyolBrandMapping> GetAllBrandMappingsAsIQueryable()
        {
            return _brandMappingRepository.Table;
        }

        public void RemoveBrandMapping(int mappingId)
        {
            _brandMappingRepository.Delete(_brandMappingRepository.Table.Where(o => o.Id == mappingId));
        }
        #endregion

        #region Attribute
        public void InsertAttributeMapping(List<TrendyolAttributeMapping> mappings)
        {
            _attributeMappingRepository.Insert(mappings);
        }

        public IQueryable<TrendyolAttributeMapping> GetAllAttributeMappingsAsIQueryable()
        {
            return _attributeMappingRepository.Table;
        }

        public void RemoveAttributePairing(int mappingId)
        {
            _attributeMappingRepository.Delete(_attributeMappingRepository.Table.Where(o => o.Id == mappingId));

        }

        public ICollection<TrendyolAttributeMapping> GetAttributeMappingsForProductVariantId(int productVariantId)
        {
            return _attributeMappingRepository.Table.Where(o => o.ProductVariantId == productVariantId).ToList();
        }

        public TrendyolAttributeMapping GetAttributeMappingById(int attributeMappingId)
        {
            return _attributeMappingRepository.Table.Where(o => o.Id == attributeMappingId).FirstOrDefault();
        }

        public bool AttributeExistsForVariant(int productVariantId, long trendyolAttributeId)
        {
            return _attributeMappingRepository.Table.Where(o => o.AttributeId == trendyolAttributeId && o.ProductVariantId == productVariantId).Any();
        }

        public void InsertAttributeMapping(TrendyolAttributeMapping mapping)
        {
            _attributeMappingRepository.Insert(mapping);
        }

        public void RemoveAttributeMappingsForProduct(int productId)
        {
            var attributes = _attributeMappingRepository.Table.Where(o => o.ProductId == productId).ToList();

            if (attributes.Count() == 0)
                return;

            _attributeMappingRepository.Delete(attributes);
        }

        #endregion

    }
}
