using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util
{
    public static class HepsiburadaHelper
    {
        /// <summary>
        /// Ürünün hepsiburada için gerekli SKU sunu oluşturur.
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>
        public static string EncodeSKU(ProductVariant product)
        {
            if (product == null)
                throw new ArgumentNullException();

            string xkodWithDash = !string.IsNullOrWhiteSpace(product.XKod) ? "-" + HepsiburadaDefaults.XKOD_PREFIX + product.XKod : "";
            string ykodWithDast = !string.IsNullOrWhiteSpace(product.YKod) ? "-" + HepsiburadaDefaults.YKOD_PREFIX + product.YKod : "";

            return StringHelper.RemoveDiacritics((product.ParentProduct.SKU + xkodWithDash + ykodWithDast).ToUpper());
        }

        /// <summary>
        /// Ürüne ait variantID değerini oluşturur
        /// </summary>
        /// <param name="sku"></param>
        /// <returns></returns>
        public static string GetVariantId(string sku)
        {
            if (string.IsNullOrEmpty(sku))
                throw new ArgumentNullException();

            string skuWithoutTRChars = StringHelper.RemoveDiacritics(sku);
            return StringHelper.RemoveSpecialCharacters(skuWithoutTRChars);
        }

        /// <summary>
        /// Prefixleri kaldırır SKU,XKOD ve YKOD döndürür.
        /// </summary>
        /// <param name="encodedSKU">HB SKU</param>
        /// <param name="xkod"></param>
        /// <param name="ykod"></param>
        /// <returns>decodedSKU, xkod, ykod</returns>
        public static string DecodeSKU(string encodedSKU, out string xkod, out string ykod)
        {
            if (string.IsNullOrWhiteSpace(encodedSKU))
                throw new ArgumentNullException();

            xkod = "";
            ykod = "";
            string decodedSKU = "";
            string kod = encodedSKU.Substring(encodedSKU.LastIndexOf('-') + 1);

            if (kod.StartsWith('Y'))
            {
                string skuBeforLastDash = "";
                if (kod.Length == 1)
                {
                    skuBeforLastDash = encodedSKU;
                }
                else
                {
                    skuBeforLastDash = encodedSKU.Substring(0, encodedSKU.LastIndexOf('-'));
                    ykod = kod.Substring(1, kod.Length - 1);

                }
                bool xkodExists = skuBeforLastDash.Substring(skuBeforLastDash.LastIndexOf('-') + 1).StartsWith('X');
                if (xkodExists)
                {
                    xkod = skuBeforLastDash.Substring(skuBeforLastDash.LastIndexOf('-') + 2);
                    decodedSKU = skuBeforLastDash.Substring(0, skuBeforLastDash.LastIndexOf('-'));
                }
                else
                {
                    decodedSKU = skuBeforLastDash;
                }

                return StringHelper.RemoveDiacritics(decodedSKU.ToUpper());
            }

            if (kod.StartsWith('X'))
            {
                if(kod.Length == 1)
                {
                    xkod = "";
                    decodedSKU = encodedSKU;
                }
                else
                {
                    xkod = kod.Substring(1, kod.Length - 1);
                    decodedSKU = encodedSKU.Substring(0, encodedSKU.LastIndexOf('-'));
                }

                return StringHelper.RemoveDiacritics(decodedSKU.ToUpper());
            }
            //buraya kadar geldiyse x ve y kod yok
            return StringHelper.RemoveDiacritics(decodedSKU.ToUpper());
        }
    }
}
