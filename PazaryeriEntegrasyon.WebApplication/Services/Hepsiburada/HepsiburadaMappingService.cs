using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public class HepsiburadaMappingService : IHepsiburadaMappingService
    {
        private readonly IRepository<HepsiburadaCategoryMapping> _categoryMappingRepository;
        private readonly IRepository<HepsiburadaAttributeMapping> _attributeMappingRepository;
        private readonly IRepository<Models.Product> _productRepository;
        private readonly IRepository<HepsiburadaBrandMapping> _brandMappingRepository;
        private readonly IRepository<Brand> _brandRepository;

        public HepsiburadaMappingService(IRepository<HepsiburadaCategoryMapping> categoryMappingRepository,
                                         IRepository<Models.Product> productRepository,
                                         IRepository<HepsiburadaAttributeMapping> attributeMappingRepository,
                                         IRepository<HepsiburadaBrandMapping> brandMappingRepository,
                                         IRepository<Brand> brandRepository)
        {
            _categoryMappingRepository = categoryMappingRepository;
            _productRepository = productRepository;
            _attributeMappingRepository = attributeMappingRepository;
            _brandMappingRepository = brandMappingRepository;
            _brandRepository = brandRepository;
        }

        public IQueryable<HepsiburadaBrandMapping> GetAllBrandMappings()
        {
            return _brandMappingRepository.Table;
        }

        public IQueryable<HepsiburadaCategoryMapping> GetAllCategoryMappingsAsIQuerable()
        {
            return _categoryMappingRepository.TableNoTracking;
        }

        public HepsiburadaCategoryMapping GetCategoryMappingForProduct(int productId)
        {
            return _categoryMappingRepository.Table.Where(o => o.CategoryId == _productRepository.TableNoTracking.Where(q => q.Id == productId).Select(q => q.CategoryId).FirstOrDefault()).FirstOrDefault();
        }

        public HepsiburadaBrandMapping GetBrandMappingById(int mappingId)
        {
            return _brandMappingRepository.Table.Where(o => o.Id == mappingId).FirstOrDefault();
        }

        public HepsiburadaCategoryMapping GetHepsiburadaCategoryMappingById(int id)
        {
            return _categoryMappingRepository.Table.Where(o => o.Id == id).FirstOrDefault();
        }

        public IQueryable<HepsiburadaAttributeMapping> GetMappingForAttribute(int productVariantId, string HBAttributeId)
        {
            return _attributeMappingRepository.Table.Where(o => o.ProductVariantId == productVariantId).Where(o => o.HBAttributeId == HBAttributeId);
        }

        public IQueryable<Brand> GetNotMappedCategories()
        {
            var existingMappings = _brandMappingRepository.TableNoTracking.Select(o => o.BrandId);

            return _brandRepository.Table.Where(o => !existingMappings.Contains(o.Id));
        }

        public void InsertAttributeMapping(List<HepsiburadaAttributeMapping> attributeMappings)
        {
            _attributeMappingRepository.Insert(attributeMappings);
        }

        public void InsertAttributeMapping(HepsiburadaAttributeMapping attributeMapping)
        {
            _attributeMappingRepository.Insert(attributeMapping);
        }

        public void InsertBrandMapping(List<HepsiburadaBrandMapping> hepsiburadaBrandMappings)
        {
            _brandMappingRepository.Insert(hepsiburadaBrandMappings);
        }

        public void InsertCategoryMapping(List<HepsiburadaCategoryMapping> mappings)
        {
            _categoryMappingRepository.Insert(mappings);
        }

        public void RemoveCategoryMapping(HepsiburadaCategoryMapping mapping)
        {
            _categoryMappingRepository.Delete(mapping);
        }

        public void RemoveBrandMapping(HepsiburadaBrandMapping mapping)
        {
            _brandMappingRepository.Delete(mapping);
        }

        public IQueryable<HepsiburadaAttributeMapping> GetAttributeMappingsAsIQuearyable()
        {
            return _attributeMappingRepository.Table;
        }

        public HepsiburadaAttributeMapping GetAttributeMappingById(int mappingId)
        {
            return _attributeMappingRepository.Table.Where(o => o.Id == mappingId).FirstOrDefault();
        }

        public void RemoveAttributeMapping(HepsiburadaAttributeMapping hepsiburadaAttributeMapping)
        {
            _attributeMappingRepository.Delete(hepsiburadaAttributeMapping);
        }

        public HepsiburadaCategoryMapping GetCategoryMappingByCategoryId(int categoryId)
        {
            return _categoryMappingRepository.Table.Where(o => o.CategoryId == categoryId).FirstOrDefault();
        }

        public HepsiburadaBrandMapping GetHepsiburadaBrandMappingByBrandId(int brandId)
        {
            return _brandMappingRepository.Table.Where(o => o.BrandId == brandId).FirstOrDefault();
        }

        public void RemoveAttributeMappingsForProduct(int productId)
        {
            var attributes = _attributeMappingRepository.Table.Where(o => o.ProductVariant.ParentProductId == productId).ToList();

            if (attributes.Count() == 0)
                return;

            _attributeMappingRepository.Delete(attributes);
        }
    }
}
