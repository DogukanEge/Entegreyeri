using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    /// <summary>
    /// İşlem geçmişiyle ilgili servis
    /// </summary>
    public interface IMarketplaceRequestHistoryService
    {
        /// <summary>
        /// Yeni bir requesti kaydeder.
        /// </summary>
        /// <param name="marketplaceRequestResult"></param>
        void InsertNewAction(MarketplaceRequestResult marketplaceRequestResult);

        void Update(List<MarketplaceRequestResult> marketplaceRequestResults);

        void Update(MarketplaceRequestResult marketplaceRequestResult);

        /// <summary>
        /// Kendisine gönderilen marketplace e yönelik request historysini çeker
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        IQueryable<MarketplaceRequestResult> GetMarketplaceRequestHistory(Marketplace marketplace);

        void RemoveRequests(IQueryable<MarketplaceRequestResult> requestResults);


        /// <summary>
        /// Tüm tabloyu IQueryable olarak döndürür.
        /// </summary>
        /// <returns></returns>
        IQueryable<MarketplaceRequestResult> GetMarketplaceRequestResults();

        /// <summary>
        /// Pazaryerine gönderilmiş fakat sırada bekleyen işlemleri çeker
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        List<MarketplaceRequestResult> GetInProgressNewProductRequest(Marketplace marketplace);


        /// <summary>
        /// Pazaryerine gönderilmiş fakat sırada bekleyen işlemleri çeker
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        List<MarketplaceRequestResult> GetInProgressUpdateProductRequests(Marketplace marketplace);

        /// <summary>
        /// Kataloğa aktarılması için gönderilmiş fakat henüz işlemde olan ürün varyantlarını döndürür.
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns>Execute edilmemiş Queryable</returns>
        IQueryable<ProductVariant> GetInProgressPublishedProductVariantsForMarketplace(Marketplace marketplace);

    }
}
