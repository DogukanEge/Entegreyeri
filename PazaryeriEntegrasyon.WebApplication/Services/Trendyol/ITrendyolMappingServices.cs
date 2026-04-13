using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    /// <summary>
    /// Trendyol ile ilgili eşleştirmelerin bulunduğu servis.
    /// </summary>
    public interface ITrendyolMappingServices
    {
        #region Brand
        /// <summary>
        /// Korgün-Trendyol marka eşleştirmelerini veritabanına kaydeder.
        /// </summary>
        /// <param name="mappings"></param>
        void InsertBrandMapping(List<TrendyolBrandMapping> mappings);

        /// <summary>
        /// Eşleştirmeyi kaldırır.
        /// </summary>
        /// <param name="mappingId"></param>
        void RemoveBrandMapping(int mappingId);

        /// <summary>
        /// TrendyolBrandMapping tablosunu iqueryable olarak döndürür.
        /// </summary>
        /// <returns></returns>
        IQueryable<TrendyolBrandMapping> GetAllBrandMappingsAsIQueryable();
        #endregion

        #region Category
        /// <summary>
        /// Korgün-Trendyol kategori eşleştirmelerini veritabanına kaydeder.
        /// </summary>
        /// <param name="mappings"></param>
        void InsertCategoryMapping(List<TrendyolCategoryMapping> mappings);

        /// <summary>
        /// Map edilmiş bütün kategorileri çeker.
        /// </summary>
        /// <returns></returns>
        List<TrendyolCategoryMapping> GetAllCategoryMappings();

        /// <summary>
        /// Map edilmiş kategorileri iqueryable olarak döndürür.
        /// </summary>
        /// <returns></returns>
        IQueryable<TrendyolCategoryMapping> GetAllCategoryMappingsAsIQuerable();


        /// <summary>
        /// Ürüne ait trendyol kategori eşleştirme verilerini çeker.
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        TrendyolCategoryMapping GetCategoryMappingForProduct(int productId);

        /// <summary>
        /// Map edilmiş kategorileri sayfalanmış olarak döndürür.
        /// </summary>
        /// <param name="page">Sayfa numarası</param>
        /// <param name="pageSize">Sayfa satır sayısı</param>
        /// <param name="totalCount">Tablodaki toplam kayıt</param>
        /// <returns></returns>
        List<TrendyolCategoryMapping> GetPagedCategoryMapping(string search, int page, int pageSize, out int totalCount);

        /// <summary>
        /// Kategori eşleştirmesini kaldırır.
        /// </summary>
        /// <param name="mappingId"></param>
        void RemoveCategoryMapping(int mappingId);
        #endregion

        #region Attribute
        /// <summary>
        /// Ürün özellik sütunlarını veritabanına kaydeder.
        /// </summary>
        /// <param name="mappings"></param>
        void InsertAttributeMapping(List<TrendyolAttributeMapping> mappings);

        void InsertAttributeMapping(TrendyolAttributeMapping mapping);

        bool AttributeExistsForVariant(int productVariantId, long trendyolAttributeId);

        /// <summary>
        /// Özellik eşleştirmelerini IQueryable olarak veritabanından çeker.
        /// </summary>
        /// <returns></returns>
        IQueryable<TrendyolAttributeMapping> GetAllAttributeMappingsAsIQueryable();


        /// <summary>
        /// Trendyol markaya ait özellik eşleştirmesini siler.
        /// </summary>
        /// <param name="mappingId">Eşleştirme Id</param>
        void RemoveAttributePairing(int mappingId);

        /// <summary>
        /// Ürüne ve varyantlarına ait bütün özellikleri kaldırır.
        /// </summary>
        /// <param name="productVariantId"></param>
        void RemoveAttributeMappingsForProduct(int productId);

        /// <summary>
        /// Varyanta ait eşleştirmeleri döndürür.
        /// </summary>
        /// <param name="productVariantId">Ürün varyant id.</param>
        /// <returns></returns>
        ICollection<TrendyolAttributeMapping> GetAttributeMappingsForProductVariantId(int productVariantId);

        /// <summary>
        /// Id'ye göre TrendyolAttributeMapping nesnesini döndürür.
        /// </summary>
        /// <param name="attributeMappingId"></param>
        /// <returns></returns>
        TrendyolAttributeMapping GetAttributeMappingById(int attributeMappingId);
        #endregion

    }
}
