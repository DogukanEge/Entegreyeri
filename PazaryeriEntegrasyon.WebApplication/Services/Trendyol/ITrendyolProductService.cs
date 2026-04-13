using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public interface ITrendyolProductService
    {
        ProductUpsertResult CreateProducts(List<PazaryeriEntegrasyon.WebApplication.Models.Product> products, out List<Models.Product> sentProducts);

        ProductUpsertResult UpdateProductPriceAndInventory(List<ProductVariant> productVariants, out List<ProductVariant> sentProducts);

        List<TrendyolClient.Model.Product> GetProducts();


        /// <summary>
        /// İşlem sonucunu kontrol eder
        /// </summary>
        /// <param name="batchRequesId">İstekten dönen batchRequesId</param>
        /// <returns>BatchResultResponse</returns>
        BatchResultResponse GetResult(string batchRequesId);
    }
}
