using Microsoft.AspNetCore.Mvc.RazorPages;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TrendyolClient.Api;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolProductService : ITrendyolProductService
    {
        #region Fields
        private readonly IProductV2ControllerApi _productControllerApiV2;
        private readonly IProductControllerApi _productControllerApi;
        private readonly ITrendyolMappingServices _trendyolMappingService;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly IPriceAdjustmentService _priceAdjustmentService;
        private readonly IColumnMappingService _columnMappingService;
        private readonly IProductPriceCalculationService _productPriceCalculationService;
        private readonly IMaskedBarcodeService _maskedBarcodeService;
        private readonly TrendyolHelper _trendyolHelper;
        private readonly IMarketplaceGeneralMappingService _marketplaceGeneralMappingService;
        private readonly IPassiveProductService _passiveProductService;
        private readonly KorgunConfiguration KorgunConfiguration;
        private readonly IYellowListService _yellowListService;
        #endregion

        #region Ctor
        public TrendyolProductService(IProductV2ControllerApi productV2ControllerApi,
                                      ITrendyolMappingServices trendyolMappingServices,
                                      IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                      IPriceAdjustmentService priceAdjustmentService,
                                      IColumnMappingService columnMappingService,
                                      IProductPriceCalculationService productPriceCalculationService,
                                      IProductControllerApi productControllerApi,
                                      IMaskedBarcodeService maskedBarcodeService,
                                      TrendyolHelper trendyolHelper,
                                      IMarketplaceGeneralMappingService marketplaceGeneralMappingService,
                                      IPassiveProductService passiveProductService,
                                      IConfigurationService<KorgunConfiguration> korgunConfigurationService,
                                      IYellowListService yellowListService)
        {
            _productControllerApiV2 = productV2ControllerApi;
            _trendyolMappingService = trendyolMappingServices;
            _trendyolConfigurationService = trendyolConfigurationService;
            _priceAdjustmentService = priceAdjustmentService;
            _columnMappingService = columnMappingService;
            _productPriceCalculationService = productPriceCalculationService;
            _productControllerApi = productControllerApi;
            _maskedBarcodeService = maskedBarcodeService;
            _trendyolHelper = trendyolHelper;
            SetBasicAuth();
            _trendyolHelper.SetUserAgent(_productControllerApiV2);
            _trendyolHelper.SetUserAgent(_productControllerApi);
            _marketplaceGeneralMappingService = marketplaceGeneralMappingService;
            _passiveProductService = passiveProductService;

            KorgunConfiguration = korgunConfigurationService.GetConfigration();
            _yellowListService = yellowListService;
        }
        #endregion

        #region Private methods

        private void SetBasicAuth()
        {
            var config = _trendyolConfigurationService.GetConfigration();
            if(config != null)
            {
                _productControllerApiV2.Configuration.Username = config.APIUsername;
                _productControllerApiV2.Configuration.Password = config.APIPassword;
                _productControllerApi.Configuration.Username = config.APIUsername;
                _productControllerApi.Configuration.Password = config.APIPassword;
            }
        }

        private CreateProductV2BatchRequest MapProductToRequest(List<PazaryeriEntegrasyon.WebApplication.Models.Product> products, out List<PazaryeriEntegrasyon.WebApplication.Models.Product> succesfullyMappedProducts, out List<string> productErrors)
        {
            productErrors = new List<string>();
            var columnMapping = _columnMappingService.GetMapping();
            succesfullyMappedProducts = new List<Models.Product>();
            CreateProductV2BatchRequest request = new CreateProductV2BatchRequest()
            {
                Items = new List<ProductV2CreateRequest>()
            };
            var configuration = _trendyolConfigurationService.GetConfigration();

            foreach (var product in products)
            {
                if (_passiveProductService.IsPassive(product, Marketplace.Trendyol))
                    continue;

                //başarıyla maplenen varyantlar için liste
                var successVariants = new List<ProductVariant>();
                var trendyolCategoryId = _trendyolMappingService.GetAllCategoryMappingsAsIQuerable().Where(o => o.CategoryId == product.CategoryId).Select(o => o.TrendyolCategoryId).FirstOrDefault();
                var trendyolBrandId = _trendyolMappingService.GetAllBrandMappingsAsIQueryable().Where(o => o.KorgunBrandId == product.KorgunBrandId).Select(o => o.TrendyolBrandId).FirstOrDefault();
                var productBasedCategory = product.ProductBasedCategoryMappings.Where(o => o.Marketplace == (int)Marketplace.Trendyol).SingleOrDefault();

                //eşleştirmelerde sorun yok devam
                if(trendyolBrandId != 0  && (trendyolCategoryId != 0 || productBasedCategory != null))
                {
                    //Varyanta göre oluştur
                    foreach(var variant in product.ProductVariants)
                    {
                        var attributeMappings = _trendyolMappingService.GetAttributeMappingsForProductVariantId(variant.Id);

                        //attribute mapping boşşa geç
                        if (attributeMappings.Count == 0)
                            continue;

                        
                        
                        //daha önce bir varyantı map edilmemiş ise listeye ekliyoruz
                        if(succesfullyMappedProducts.Count(o => o.Id == product.Id) == 0)
                        {
                            succesfullyMappedProducts.Add(product);
                        }

                        var productName = "";

                        if (variant.ProductType == (int)ProductType.Derived)
                        {
                            productName = variant.GeneratedName;
                        }
                        else if (variant.ProductType == (int)ProductType.Simple)
                        {
                            //mutaf rengin isme eklenmesi

                            productName = product.Name +" "+ variant.XTanim;
                        }
                        else
                            throw new Exception("Unknown product type");

                        string barcode = "";

                        if(variant.ProductVariantBarcodeMapping == null)
                        {
                            barcode = _maskedBarcodeService.GenerateBarcodeForProductVariant(variant.Id);
                        }
                        else
                        {
                            barcode = variant.ProductVariantBarcodeMapping.Barcode;
                        }

                        if (string.IsNullOrEmpty(barcode))
                            throw new ApplicationException($"Masked barcode can not be empty. VariantID: {variant.Id}");

                        if (productName.Length >= 100)
                            productName = productName.Substring(0, 99);

                        string sku = configuration.EnablePreFix ? $"{configuration.Prefix}-{product.SKU}" : product.SKU;
                        string modelCode = configuration.EnableModelCodePrefix ? $"{configuration.ModelCodePrefix}-{product.SKU}" : product.SKU;

                        var stockQuantitty = variant.StockQuantity;

                        if (KorgunConfiguration.UseSafetyStock)
                            stockQuantitty = stockQuantitty - KorgunConfiguration.SafetyStockAmount;

                        ProductV2CreateRequest item = new ProductV2CreateRequest
                        {
                            Barcode = barcode,
                            Title = productName,
                            ProductMainId = modelCode,
                            BrandId = trendyolBrandId,
                            CategoryId = productBasedCategory != null ? productBasedCategory.MarketplaceCategoryId : trendyolCategoryId,
                            CurrencyType = product.CurrencyType,
                            Quantity = stockQuantitty < 0 ? 0: stockQuantitty,
                            StockCode = sku,
                            //desi miktarı?
                            DimensionalWeight = 1,
                            Description = string.IsNullOrWhiteSpace(variant.Description) ? variant.ParentProduct.Name : variant.Description,
                            CargoCompanyId = configuration.ShippingProviderId,
                            VatRate = product.VatRate
                        };

                        ProductPriceCalculation priceCalc;

                        try
                        {
                            priceCalc = _productPriceCalculationService.CalculatePriceForMarketplace(variant, Marketplace.Trendyol);
                        }
                        catch(ProductException ex)
                        {
                            productErrors.Add(ex.Message);
                            continue;
                        }

                        item.SalePrice = priceCalc.SalePrice;
                        item.ListPrice = priceCalc.ListPrice;
                        

                        //özelliklerin eklenmesi
                        List<AttributeV2Request> attributeV2Requests = new List<AttributeV2Request>();

                        foreach (var attributeMapping in attributeMappings)
                        {
                            if (attributeMapping.ForcePublish != null)
                                continue;
                            AttributeV2Request attribute = new AttributeV2Request()
                            {
                                AttributeId = attributeMapping.AttributeId,
                                AttributeValueId = attributeMapping.AttributeValueId,
                                CustomAttributeValue = attributeMapping.CustomValue
                            };                   
                            attributeV2Requests.Add(attribute);
                        }


                        //kategoriye ait genel eşleştirme var mı?
                        var generalMappings = _marketplaceGeneralMappingService.GetMarketplaceGeneralMappings(Marketplace.Trendyol)
                                             .Where(o => (o.XKod == variant.XKod || o.YKod == variant.YKod) && o.CategoryId == product.CategoryId)
                                             .ToList();

                        //varsa çek şu anki attribute eşleştirmelere bak aynı attribute id varsa pas geç
                        foreach (var generalMapping in generalMappings)
                        {
                            if (!attributeV2Requests.Select(o => o.AttributeId.ToString()).Contains(generalMapping.AttributeId))
                            {
                                long.TryParse(generalMapping.AttributeId, out long attributeId);
                                long? parsedAttributeId = attributeId == default(long) ? null : (long?)attributeId;

                                long.TryParse(generalMapping.AttributeValue, out long attributeValue);
                                long? parsedAttributeValue = attributeValue == default(long) ? null : (long?)attributeValue;

                                attributeV2Requests.Add(new AttributeV2Request()
                                {
                                    AttributeId = parsedAttributeId,
                                    AttributeValueId = parsedAttributeValue,
                                    CustomAttributeValue = generalMapping.AttributeCustomValue
                                });
                            }
                        }

                        item.Attributes = attributeV2Requests;

                        //resimlerin eklenmesi
                        List<ProductImageRequest> productImageRequests = new List<ProductImageRequest>();

                        var pictureCount = variant.ProductPictures.Count;
                        int trendyolMaxPictureCount = 8;
                        var picturesToSend = pictureCount >= trendyolMaxPictureCount ? variant.ProductPictures.OrderBy(o => o.DisplayOrder).Take(trendyolMaxPictureCount) : variant.ProductPictures.OrderBy(o => o.DisplayOrder);
                        foreach (var image in picturesToSend)
                        {
                            productImageRequests.Add(new ProductImageRequest()
                            {
                                Url = image.URL
                            });
                        }

                        item.Images = productImageRequests;

                        request.Items.Add(item);

                        successVariants.Add(variant);

                        //varyanta ait daha önce listeye eklenmiş productı çektik
                        var currentProduct = succesfullyMappedProducts.Where(o => o.ProductVariants.Contains(variant)).FirstOrDefault();
                        currentProduct.ProductVariants = successVariants;
                    }
                }
            }
            return request;
        }
        #endregion

        #region Methods
        public ProductUpsertResult CreateProducts(List<PazaryeriEntegrasyon.WebApplication.Models.Product> products, out List<Models.Product> sentProducts)
        {
            var result = new ProductUpsertResult();
            var request = MapProductToRequest(products, out List<PazaryeriEntegrasyon.WebApplication.Models.Product>  succesfullyMappedProducts, out List<string> productErrors);

            sentProducts = succesfullyMappedProducts;

            if (request.Items.Count == 0)
                return new ProductUpsertResult();


            result.RequestId = _productControllerApiV2.CreateProductsUsingPOST1(request, _trendyolConfigurationService.GetConfigration().SupplierId).BatchRequestId;
            result.ErrorMessages = productErrors;

            return result;
        }

        public ProductUpsertResult UpdateProductPriceAndInventory(List<Models.ProductVariant> products, out List<ProductVariant> sentProducts)
        {
            sentProducts = new List<ProductVariant>();
            var configuration = _trendyolConfigurationService.GetConfigration();
            var result = new ProductUpsertResult();

            ProductPriceAndInventoryUpdateBatchRequest request = new ProductPriceAndInventoryUpdateBatchRequest();
            request.Items = new List<ProductPriceAndInventoryUpdate>();
            request.Items = new List<ProductPriceAndInventoryUpdate>();

            var yellowList = _yellowListService.GetAllYellowList();

            foreach (var product in products)
            {
                ProductPriceCalculation priceCalc;
                var isPassive = _passiveProductService.IsProductPassive(product.ParentProductId, Marketplace.Trendyol);

                if (isPassive)
                {
                    priceCalc = new ProductPriceCalculation()
                    {
                        ListPrice = 0,
                        SalePrice = 0
                    };
                }
                else
                {
                    try
                    {
                        priceCalc = _productPriceCalculationService.CalculatePriceForMarketplace(product, Marketplace.Trendyol);
                    }
                    catch (ProductException ex)
                    {
                        result.ErrorMessages.Add(ex.Message);
                        continue;
                    }
                }
                
                var barcode = "";

                if(product.ProductVariantBarcodeMapping == null)
                {
                    barcode = _maskedBarcodeService.GetMaskedBarcodeForVariantId(product.Id);
                }

                if (string.IsNullOrEmpty(barcode))
                    throw new ApplicationException($"Masked barcode can not be found. VariantId:{product.Id}");

                var stockQuantity = product.StockQuantity < 0 ? 0 : product.StockQuantity;

                if (KorgunConfiguration.UseSafetyStock)
                    stockQuantity = stockQuantity - KorgunConfiguration.SafetyStockAmount;

                if (isPassive)
                    stockQuantity = 0;

                #region Yellow List Section
                // [Author = "Melih Akkose"] -> Düzenleyen

                var variantIds = yellowList.Select(c=> c.VariantId).Distinct().ToList();
                if (variantIds.Contains(product.Id))
                {
                    request.Items.Add(new ProductPriceAndInventoryUpdate()
                    {
                        Barcode = barcode,
                        Quantity = stockQuantity <= 0 ? 0 : stockQuantity
                    });
                }
                else
                {
                    request.Items.Add(new ProductPriceAndInventoryUpdate()
                    {
                        Barcode = barcode,
                        ListPrice = priceCalc.ListPrice,
                        Quantity = stockQuantity <= 0 ? 0 : stockQuantity,
                        SalePrice = priceCalc.SalePrice
                    });
                }
                #endregion

                sentProducts.Add(product);
            }

            var requestId =  _productControllerApi.UpdatePriceAndInventoryUsingPOST(request, configuration.SupplierId).BatchRequestId;

            result.RequestId = requestId;

            return result;
        }

        public BatchResultResponse GetResult(string batchRequesId)
        {
            var configuration = _trendyolConfigurationService.GetConfigration();
            return _productControllerApi.GetBatchRequestResultUsingGET(batchRequesId, configuration.SupplierId);
        }

        public List<TrendyolClient.Model.Product> GetProducts()
        {
            var configuration = _trendyolConfigurationService.GetConfigration();

            PageableResultProduct pageableResultProduct = new PageableResultProduct();

            List<TrendyolClient.Model.Product> publishedProducst = new List<TrendyolClient.Model.Product>();

            int itemsPerPage = 200;
            var products =  _productControllerApi.FilterProductsUsingGET(configuration.SupplierId, size: itemsPerPage);

            //ilk sayfadaki ürünleri ekledik
            foreach(var product in products.Content)
            {
                publishedProducst.Add(product);
            }

            int page = 1;

            //tüm sayfalardaki ürünleri çekiyoruz
            while (products.TotalPages != page)
            {
                //blok yememek için 20 sayfada 1 15 saniye bekleme 
                if (page % 20 == 0)
                    Thread.Sleep(15000);
                var pagedProducts = _productControllerApi.FilterProductsUsingGET(configuration.SupplierId, page: page, size: itemsPerPage);

                foreach(var product in pagedProducts.Content)
                {
                    publishedProducst.Add(product);
                }

                page += 1;
                
            }

            return publishedProducst;

            
        }


        #endregion
    }
}
