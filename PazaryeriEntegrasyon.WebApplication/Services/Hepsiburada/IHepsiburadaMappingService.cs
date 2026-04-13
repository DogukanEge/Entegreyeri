using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public interface IHepsiburadaMappingService
    {
        void InsertCategoryMapping(List<HepsiburadaCategoryMapping> mappings);

        IQueryable<HepsiburadaCategoryMapping> GetAllCategoryMappingsAsIQuerable();

        HepsiburadaCategoryMapping GetHepsiburadaCategoryMappingById(int id);

        void RemoveCategoryMapping(HepsiburadaCategoryMapping mapping);

        /// <summary>
        /// Ürüne ait Hepsiburada kategori eşleştirmesini çeker
        /// </summary>
        /// <param name="productId">Ürün ID</param>
        /// <returns></returns>
        HepsiburadaCategoryMapping GetCategoryMappingForProduct(int productId);

        void InsertAttributeMapping(List<HepsiburadaAttributeMapping> attributeMappings);

        void InsertAttributeMapping(HepsiburadaAttributeMapping attributeMapping);

        /// <summary>
        /// Ürün ve Özelliğe ait eşleştirme(leri) döndürür.
        /// </summary>
        /// <param name="productVariantId">Ürün varyant ID</param>
        /// <param name="HBAttributeId">Hepsiburada özellik ID</param>
        /// <returns></returns>
        IQueryable<HepsiburadaAttributeMapping> GetMappingForAttribute(int productVariantId, string HBAttributeId);

        IQueryable<Brand> GetNotMappedCategories();

        void InsertBrandMapping(List<HepsiburadaBrandMapping> hepsiburadaBrandMappings);

        IQueryable<HepsiburadaBrandMapping> GetAllBrandMappings();

        HepsiburadaBrandMapping GetBrandMappingById(int mappingId);

        HepsiburadaBrandMapping GetHepsiburadaBrandMappingByBrandId(int brandId);

        void RemoveBrandMapping(HepsiburadaBrandMapping mapping);

        IQueryable<HepsiburadaAttributeMapping> GetAttributeMappingsAsIQuearyable();

        HepsiburadaAttributeMapping GetAttributeMappingById(int mappingId);

        void RemoveAttributeMapping(HepsiburadaAttributeMapping hepsiburadaAttributeMapping);

        void RemoveAttributeMappingsForProduct(int productId);

        HepsiburadaCategoryMapping GetCategoryMappingByCategoryId(int categoryId);
    }
}
