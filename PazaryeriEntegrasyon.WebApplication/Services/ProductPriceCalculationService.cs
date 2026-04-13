using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class ProductPriceCalculationService : IProductPriceCalculationService
    {
        #region Fields
        private readonly IConfigurationService<TrendyolConfiguration> _trenyolConfigurationService;
        private readonly IPriceAdjustmentService _priceAdjustmentService;
        private readonly ICategoryService _categoryService;
        private readonly IConfigurationService<HepsiburadaConfiguration> _hepsiburadaConfigurationService;
        private readonly IConfigurationService<KorgunConfiguration> _korgunConfigurationService;
        #endregion

        #region Properties
        KorgunConfiguration korgunConfiguration;
        #endregion

        #region Ctor
        public ProductPriceCalculationService(IConfigurationService<TrendyolConfiguration> trenyolConfigurationService,
                                              IPriceAdjustmentService priceAdjustmentService,
                                              ICategoryService categoryService,
                                              IConfigurationService<HepsiburadaConfiguration> hepsiburadaConfigurationService,
                                              IConfigurationService<KorgunConfiguration> korgunConfigurationService)
        {
            _trenyolConfigurationService = trenyolConfigurationService;
            _priceAdjustmentService = priceAdjustmentService;
            _categoryService = categoryService;
            _hepsiburadaConfigurationService = hepsiburadaConfigurationService;
            _korgunConfigurationService = korgunConfigurationService;

            korgunConfiguration = _korgunConfigurationService.GetConfigration();
        }
        #endregion

        #region Methods

        private double BeautifyPrice(double price)
        {
            if (korgunConfiguration.BeautifyPrices)
                return Math.Round(Math.Round(price) - 0.01, 2);
            else
                return price;
        }

        private void ValidatePricesAndThrowExceptionIfNotValid(ProductPriceCalculation productPriceCalculation, ProductVariant productVariant)
        {
            //ürün fiyatı 1 ve altında ise
            if (productPriceCalculation.SalePrice <= 1)
                throw new ProductException($"{productVariant.Barcode} barkod numaralı üründe satış fiyatı hatası tespit edildi. Hesaplanan satış fiyatı: {productPriceCalculation.SalePrice}");

            //satış fiyatı liste fiyatından büyük ise
            if (productPriceCalculation.SalePrice > productPriceCalculation.ListPrice)
                throw new ProductException($"{productVariant.Barcode} barkod numaralı üründe liste fiyatı satış fiyatından yüksek girilmiş. Satış Fiyatı: {productPriceCalculation.SalePrice}, Liste Fiyatı. {productPriceCalculation.ListPrice}");
        }
        

        public ProductPriceCalculation CalculatePriceForMarketplace(ProductVariant productVariant, Marketplace marketplace)
        {
            if (productVariant == null)
                throw new ArgumentNullException();

            ProductPriceCalculation productPriceCalculation = new ProductPriceCalculation();

            var priceAdjustmentForCategory = _priceAdjustmentService.GetPriceAdjustmentForCategoryId(_categoryService.GetCategoryByProductId(productVariant.ParentProductId).Id, marketplace);

            var priceAdjustmentForProduct = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplace(productVariant.Id, marketplace);

            var price2 = productVariant.Price2 ?? 0;

            int? generalPriceAdjusmtmentPercentage = null;

            if((int)productVariant.Price == 0 && (int)price2 == 0) 
            {
                return new ProductPriceCalculation()
                {
                    ListPrice = 0,
                    SalePrice = 0
                };
            }

            //ürün bazlı fiyat var
            if(priceAdjustmentForProduct != null)
            {
                //yüzdelik bazda artış
                if (priceAdjustmentForProduct.AdjustmentPercentage != null && priceAdjustmentForProduct.AdjustmentPercentage > 0)
                {
                    var listPrice = price2 + (price2 * priceAdjustmentForProduct.AdjustmentPercentage / 100);
                    var salePrice = productVariant.Price + (productVariant.Price * (double)priceAdjustmentForProduct.AdjustmentPercentage / 100);

                    //fiyat2 0 yani girilmemiş bu durumda listPrice salePrice ile aynı
                    if (listPrice == 0)
                        listPrice = salePrice;

                    //fiyat2 boş değil yani indirimli satış fiyatı
                    else
                    {
                        //fiyat2 = fiyat1 , fiyat1 = fiyat2 yaptık.
                        (listPrice, salePrice) = (salePrice, (double)listPrice);
                    }

                    productPriceCalculation.SalePrice = salePrice;
                    productPriceCalculation.ListPrice = listPrice;
                }
                //hem satış hem liste fiyatı var
                else if (priceAdjustmentForProduct.SalePrice != null && priceAdjustmentForProduct.ListPrice != null)
                {
                    var salePrice = (double)priceAdjustmentForProduct.SalePrice;
                    var listPrice = (double)priceAdjustmentForProduct.ListPrice;

                    productPriceCalculation.SalePrice = salePrice;
                    productPriceCalculation.ListPrice = listPrice;
                }
                //yalnızca satış fiyatı var
                else if (priceAdjustmentForProduct.SalePrice != null)
                {
                    var salePrice = (double)priceAdjustmentForProduct.SalePrice;
                    var listPrice = (double)priceAdjustmentForProduct.SalePrice;

                    productPriceCalculation.SalePrice = salePrice;
                    productPriceCalculation.ListPrice = listPrice;
                }
                //hata
                else
                    throw new ProductException($"{productVariant.Barcode} barkod numaralı üründe satış fiyatı boş");

                if (productPriceCalculation.ListPrice != null)
                    productPriceCalculation.ListPrice = BeautifyPrice((double)productPriceCalculation.ListPrice);

                productPriceCalculation.SalePrice = BeautifyPrice(productPriceCalculation.SalePrice);

                ValidatePricesAndThrowExceptionIfNotValid(productPriceCalculation, productVariant);
                return productPriceCalculation;

            }

            if (marketplace == Marketplace.Trendyol)
                generalPriceAdjusmtmentPercentage = _trenyolConfigurationService.GetConfigration().PriceAdjustmentPercentage;
            else if (marketplace == Marketplace.Hepsiburada)
                generalPriceAdjusmtmentPercentage = _hepsiburadaConfigurationService.GetConfigration().PriceAdjustmentPercentage;
                


            //genel olarak fiyat değiştirme var
            if (generalPriceAdjusmtmentPercentage != null)
            {
                //genel olarak fiyat değiştirme var aynı zamanda kategori için fiyat değiştirme var
                if(priceAdjustmentForCategory != null && priceAdjustmentForCategory.AdjustPercentage > 0)
                {
                    //Satış fiyatı düşük olunca üstü çizilen fiyat
                    //Korgünde fiyat2 indirimli olan fiyat oluyor
                    //fiyat 2 var satış fiyatı : fiyat2, listeFiyatı : fiyat1       
                    var listPrice = price2 + (price2 * priceAdjustmentForCategory.AdjustPercentage / 100);
                    var salePrice = productVariant.Price + (productVariant.Price * priceAdjustmentForCategory.AdjustPercentage / 100);

                    //fiyat2 0 yani girilmemiş bu durumda listPrice salePrice ile aynı
                    if (listPrice == 0)
                        listPrice = salePrice;

                    //fiyat2 boş değil yani indirimli satış fiyatı
                    else
                    {
                        //fiyat2 = fiyat1 , fiyat1 = fiyat2 yaptık.
                        (listPrice, salePrice) = (salePrice, (double)listPrice);
                    }

                    productPriceCalculation.SalePrice = salePrice;
                    productPriceCalculation.ListPrice = listPrice;
                }

                else if (generalPriceAdjusmtmentPercentage != 0)
                {
                    //Satış fiyatı düşük olunca üstü çizilen fiyat
                    //Korgünde fiyat2 indirimli olan fiyat oluyor
                    //fiyat 2 var satış fiyatı : fiyat2, listeFiyatı : fiyat1                     
                    var listPrice = price2 + (price2 * generalPriceAdjusmtmentPercentage / 100);
                    var salePrice = productVariant.Price + (productVariant.Price * generalPriceAdjusmtmentPercentage / 100);

                    //fiyat2 0 yani girilmemiş bu durumda listPrice salePrice ile aynı
                    if (listPrice == 0)
                        listPrice = salePrice;
                    //fiyat2 boş değil yani indirimli satış fiyatı
                    else
                    {
                        //fiyat2 = fiyat1 , fiyat1 = fiyat2 yaptık.
                        (listPrice, salePrice) = (salePrice, (double)listPrice);
                    }

                    productPriceCalculation.SalePrice = Convert.ToDouble(salePrice);
                    productPriceCalculation.ListPrice = listPrice;
                }
            }
            //genel olarak fiyat değiştirme yok
            else if (generalPriceAdjusmtmentPercentage == null)
            {
                if (priceAdjustmentForCategory != null && priceAdjustmentForCategory.AdjustPercentage != 0)
                {
                    //Satış fiyatı düşük olunca üstü çizilen fiyat
                    //Korgünde fiyat2 indirimli olan fiyat oluyor
                    //fiyat 2 var satış fiyatı : fiyat2, listeFiyatı : fiyat1       
                    var listPrice = price2 + (price2 * priceAdjustmentForCategory.AdjustPercentage / 100);
                    var salePrice = productVariant.Price + (productVariant.Price * priceAdjustmentForCategory.AdjustPercentage / 100);

                    //fiyat2 0 yani girilmemiş bu durumda listPrice salePrice ile aynı
                    if (listPrice == 0)
                        listPrice = salePrice;

                    //fiyat2 boş değil yani indirimli satış fiyatı
                    else
                    {
                        //fiyat2 = fiyat1 , fiyat1 = fiyat2 yaptık.
                        (listPrice, salePrice) = (salePrice, (double)listPrice);
                    }

                    productPriceCalculation.SalePrice = salePrice;
                    productPriceCalculation.ListPrice = listPrice;
                }
                //fiyat değişikliği yok
                else
                {
                    var listPrice = price2;
                    var salePrice = productVariant.Price;

                    //fiyat2 0 yani girilmemiş bu durumda listPrice salePrice ile aynı
                    if (listPrice == 0)
                        listPrice = salePrice;

                    //fiyat2 boş değil yani indirimli satış fiyatı
                    else
                    {
                        //fiyat2 = fiyat1 , fiyat1 = fiyat2 yaptık.
                        (listPrice, salePrice) = (salePrice, (double)listPrice);
                    }

                    productPriceCalculation.SalePrice = salePrice;
                    productPriceCalculation.ListPrice = listPrice;
                }
            }


            //fiyatları güzelleştir
            productPriceCalculation.SalePrice = BeautifyPrice(productPriceCalculation.SalePrice);

            if (productPriceCalculation.ListPrice != null)
                productPriceCalculation.ListPrice = BeautifyPrice((double)productPriceCalculation.ListPrice);

            ValidatePricesAndThrowExceptionIfNotValid(productPriceCalculation, productVariant);
            return productPriceCalculation;
        }

        #endregion
    }
}
