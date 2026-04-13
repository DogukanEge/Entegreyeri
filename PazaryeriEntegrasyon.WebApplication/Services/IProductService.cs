using Korgun.Model;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.DTO;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IProductService
    {

        #region Product
        /// <summary>
        /// Veritabanına ürün kaydeder.
        /// </summary>
        /// <param name="product"></param>
        void InsertProduct(Product product);

        /// <summary>
        /// Veritabanına toplu ürün kaydeder.
        /// </summary>
        /// <param name="products"></param>
        void InsertProduct(IEnumerable<Product> products);

        /// <summary>
        /// Bütün ürünleri IQueryable olarak döndürür.
        /// </summary>
        /// <returns></returns>
        IQueryable<Product> GetAllProductsAsIQueryable();

        /// <summary>
        /// Id ye göre ürün çeker.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Product GetProductById(int id);

        IQueryable<Product> GetProductBySku(string SKU);

        IQueryable<Product> GetProductBySkuWithoutDiatrics(string SKU);

        Product GetProducyByIdNonTracking(int id);

        IQueryable<Product> GetAllProductsAsIQueryableNoTracking();

        void UpdateProduct(Product product);

        void UpdateProducts(List<Product> products);

        /// <summary>
        /// General attribute mapping yapılmamış X kodları çeker
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        IQueryable<ProductXCodeDTO> GetNotMappedDistinctXCodeDTOs(int categoryId, Marketplace marketplace);

        /// <summary>
        /// General attribute mapping yapılmamış Y kodları çeker
        /// </summary>
        /// <param name="categoryId"></param>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        IQueryable<ProductYCodeDTO> GetNotMappedDistinctYCodeDTOs(int categoryId, Marketplace marketplace);

        ProductVariant GetProductByVariantId(int id);
        #endregion

        #region ProductVariant

        bool BarcodeExists(string barcode);

        IQueryable<ProductVariant> GetAllProductVariants();

        IQueryable<ProductVariant> GetAllProductVariantsNoTracking();

        /// <summary>
        /// Ürün varyantının fotoğraflarını çeker
        /// </summary>
        /// <param name="variantId">Varyant ID</param>
        /// <returns></returns>
        List<ProductVariantPicture> GetProductVariantPicturesByVariantId(int variantId);

        /// <summary>
        /// Barkoda ait ürün varyantını döndürür.
        /// </summary>
        /// <param name="barcode">Barkod</param>
        /// <returns>Ürün varyantı</returns>
        ProductVariant GetProductVariantByBardoce(string barcode);

        void UpdateProductVariant(List<ProductVariant> variants);

        ProductVariant GetProductVariantById(int id);

        void InsertProductVariant(ProductVariant productVariant);

        #endregion

        #region Pictures

        void ResetPictures();
        ProductVariantPicture GetPictureById(int id);

        void UpdatePicture(ProductVariantPicture productVariantPicture);

        void RemovePicture(ProductVariantPicture productVariantPicture);

        void UpdatePictureURLs(string baseUrlForPictures, string oldValue);

        #endregion

        void InitKorgunProducts();

    }
}
