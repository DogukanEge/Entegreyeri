using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class MaskedBarcodeService : IMaskedBarcodeService
    {
        #region Fields
        private readonly IRepository<ProductVariant> _productVariantRepository;
        private readonly IRepository<ProductVariantBarcodeMapping> _barcodeMappingRepository;
        #endregion

        #region Ctor
        public MaskedBarcodeService(IRepository<ProductVariant> productVariantRepository,
                                    IRepository<ProductVariantBarcodeMapping> barcodeMappingRepository)
        {
            _productVariantRepository = productVariantRepository;
            _barcodeMappingRepository = barcodeMappingRepository;
        }
        #endregion

        #region Private
        private string Generate13DigitBarcode()
        {
            var prefix = "EY";
            var seperator = "-";
            Random random = new Random();
            const string chars = "0123456789ERTYUOPASDFGHJKLZCVBNM";
            var generated10Digit = new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return prefix + seperator + generated10Digit;
        }
        #endregion

        #region Methods
        public string GenerateBarcodeForProductVariant(int productVariantId)
        {
            var barcodeExists = _barcodeMappingRepository.TableNoTracking.Where(o => o.ProductVariantId == productVariantId).Any();

            if (barcodeExists)
                throw new ApplicationException($"Masked barcode already exists for variant with ID: {productVariantId}");

            //var maskedBarcode = Generate13DigitBarcode();

            var variant = _productVariantRepository.Table.Where(o => o.Id == productVariantId).FirstOrDefault();

            variant.ProductVariantBarcodeMapping = new ProductVariantBarcodeMapping()
            {
                ProductVariantId = variant.Id,
                Barcode = variant.Barcode
            };

            _productVariantRepository.Update(variant);

            return variant.Barcode;
        }

        public ProductVariant GetVariantByMaskedBarcode(string maskedBarcode)
        {
            if (string.IsNullOrEmpty(maskedBarcode))
                throw new ArgumentNullException("Maskedbarcode is null or empty");

            var variant = _productVariantRepository.Table.Where(o => o.ProductVariantBarcodeMapping.Barcode == maskedBarcode).SingleOrDefault();

            return variant;
        }

        public void RemoveMaskedBarcode(string maskedBarcode)
        {
            var entity = _barcodeMappingRepository.Table.Where(o => o.Barcode == maskedBarcode).Single();

            _barcodeMappingRepository.Delete(entity);
        }

        public bool MaskedBarcodeExistsForVariantId(int variantId)
        {
            return _barcodeMappingRepository.Table.Any(o => o.ProductVariantId == variantId);
        }

        public string GetMaskedBarcodeForVariantId(int productVariantId)
        {
            return _barcodeMappingRepository.TableNoTracking.Where(o => o.ProductVariantId == productVariantId).Select(o => o.Barcode).FirstOrDefault();
        }
        #endregion
    }
}
