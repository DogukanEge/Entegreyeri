using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IMaskedBarcodeService
    {
        /// <summary>
        /// Maskelenmiş barkoda göre ürünü çeker.
        /// </summary>
        /// <param name="maskedBarcode"></param>
        /// <returns></returns>
        ProductVariant GetVariantByMaskedBarcode(string maskedBarcode);

        string GenerateBarcodeForProductVariant(int productVariantId);

        string GetMaskedBarcodeForVariantId(int productVariantId);

        void RemoveMaskedBarcode(string maskedBarcode);

        /// <summary>
        /// Varynata ait barkod maskeleme varmı kontrol eder.
        /// </summary>
        /// <param name="variantId"></param>
        /// <returns></returns>
        bool MaskedBarcodeExistsForVariantId(int variantId);
    }
}
