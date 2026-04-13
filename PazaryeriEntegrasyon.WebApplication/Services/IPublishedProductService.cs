using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IPublishedProductService
    {
        IQueryable<ProductVariant> GetNonPublishedVariantForMarketplaceksAsIQueryable(Marketplace marketplace);

        PublishedProduct GetPublishedProductForVariantIdAndMarketplace(int productVariantId, Marketplace marketplace);

        void UpdatePublishedProductStatus(PublishedProduct publishedProduct, PublishedProductStatus newStatus);

        IQueryable<PublishedProduct> GetPublishedProductForMarketplaceAndStatus(Marketplace marketplace, PublishedProductStatus status);

        IQueryable<Product> GetNonPublishedProductsForMarketplaceQueryable(Marketplace marketplace);

        IQueryable<PublishedProduct> GetPublishedProductForMarketplaceAndStatusNoTracking(Marketplace marketplace, PublishedProductStatus status);

        IQueryable<PublishedProduct> GetAll();

        /// <summary>
        /// Marketplace için publish edilmemiş productları çeker.
        /// </summary>
        /// <param name="marketplace">Mağaza</param>
        /// <returns></returns>
        List<Product> GetNonPublishedProductsForMarketplace(Marketplace marketplace);

        /// <summary>
        /// Ürün yayınlandığında kayı etmek için kullanılır
        /// </summary>
        /// <param name="publishedProduct">Ürün yayınlama bilgileri</param>
        void InsertPublishedProduct(PublishedProduct publishedProduct);


        /// <summary>
        /// Yayınlanan ürünleri kaydetmek için kullanılır.
        /// </summary>
        /// <param name="publishedProducts">Yayınlanan ürün listesi</param>
        void InsertPublishedProducts(IList<PublishedProduct> publishedProducts);


        /// <summary>
        /// Yayınlanmış ürünü silmek için kullanılır.
        /// </summary>
        /// <param name="productVariantId">Ürün Varyant ID</param>
        /// <param name="marketplace">Pazaryeri</param>
        void RemovePublishedProduct(int productVariantId, Marketplace marketplace);


        /// <summary>
        /// Parametre olarak gönderilen marketplacete satışa sunulmuş ürünleri çeker.
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        List<Product> GetPagedPublishedProductsForMarketplace(Marketplace marketplace, string search, int page, int pageSize, out int totalCount);


        bool IsProductVariantPublished(Marketplace marketplace, int variantId);

        List<PublishedProduct> GetPublishedProductsForMarketplace(Marketplace marketplace);

        List<PublishedProduct> GetPublishedProductForMarketplaceAndCategory(Marketplace marketplace, int categoryId);

    }
}
