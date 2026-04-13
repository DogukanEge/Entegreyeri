using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public interface ITrendyolIntegrationService
    {
        /// <summary>
        /// Ürün oluşturma requestlerinin sonuçlarını kontrol edip sistemi günceller
        /// </summary>
        RunTimeInfo CheckProductCreateRequestForTrendyol();

        /// <summary>
        /// update edilmiş ürünleri kontrol etmek için kullanılır
        /// </summary>
        RunTimeInfo CheckUpdateRequestForTrendyol();

        /// <summary>
        /// Siparişleri trendyoldan çeker ve sisteme kaydeder
        /// </summary>
        RunTimeInfo GetOrdersFromTrendyol();

        /// <summary>
        /// Verilen sipariş numaralarını Trendyoldan tekrar çeker.
        /// </summary>
        RunTimeInfo ImportOrdersFromTrendyolByOrderNumbers(IEnumerable<string> orderNumbers);

        /// <summary>
        /// Güncelleme kuyruğunda bekleyen ürünleri trendyolda günceller.
        /// </summary>
        RunTimeInfo UpdatePriceOrStockForTrendyol();

        /// <summary>
        /// Trendyolda açılması gereken yeni ürün varmı kontrol edip var ise oluşturur
        /// </summary>
        RunTimeInfo CheckNewProductsForTrendyol();
    }
}
