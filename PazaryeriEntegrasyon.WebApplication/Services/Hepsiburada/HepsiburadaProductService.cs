using DocumentFormat.OpenXml.Spreadsheet;
using HBClient.Api;
using HBClient.Client;
using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public class HepsiburadaProductService : IHepsiburadaProductService
    {
        #region Fields
        private readonly CatalogController _catalogController;
        private readonly IMemoryCacheManager _memoryCacheManager;
        private readonly IConfigurationService<HepsiburadaConfiguration> _configService;
        private readonly ListingController _listingController;
        private readonly IHepsiburadaMappingService _hepsiburadaMappingService;
        private readonly IMaskedBarcodeService _maskedBarcodeService;
        private readonly IMarketplaceSKUService _marketplaceSkuService;
        private readonly IProductPriceCalculationService _priceCalculationService;
        private readonly KorgunConfiguration KorgunConfiguration;
        #endregion

        #region Ctor
        public HepsiburadaProductService(CatalogController catalogController,
                                         IMemoryCacheManager memoryCacheManager,
                                         IConfigurationService<HepsiburadaConfiguration> configService,
                                         ListingController listingController,
                                         IHepsiburadaMappingService hepsiburadaMappingService,
                                         IMaskedBarcodeService maskedBarcodeService,
                                         IMarketplaceSKUService marketplaceSkuService,
                                         IProductPriceCalculationService priceCalculationService,
                                         IConfigurationService<KorgunConfiguration> korgunConfigurationService)
        {
            _catalogController = catalogController;
            _memoryCacheManager = memoryCacheManager;
            _configService = configService;
            _listingController = listingController;
            _hepsiburadaMappingService = hepsiburadaMappingService;
            _maskedBarcodeService = maskedBarcodeService;
            _marketplaceSkuService = marketplaceSkuService;
            _priceCalculationService = priceCalculationService;
            KorgunConfiguration = korgunConfigurationService.GetConfigration();
        }
        #endregion

        #region Private Methods
        private Authenticate GetAuthToken()
        {
            var authToken = _memoryCacheManager.Get<Authenticate>("HBToken");

            if (authToken != null)
                return authToken;

            var config = _configService.GetConfigration();

            if (config == null)
                throw new ArgumentNullException();

            var authReq = new AuthRequest()
            {
                AuthenticationType = "INTEGRATOR",
                Password = config.APIPassword,
                Username = config.APIUsername
            };

            var auth = _catalogController.GetAuthTokenWithPOST(authReq);

            _memoryCacheManager.Set(auth, "HBToken", 2);

            return auth;
        }

        private void ConfigureListingControllerAuth(HepsiburadaConfiguration config)
        {
            _listingController.Configuration.Username = config.MerchantId;
            _listingController.Configuration.Password = config.APIPassword;
            _listingController.Configuration.UserAgent = config.APIUsername;
        }

        private void ConfigureCatalogControllerAuth(HepsiburadaConfiguration config)
        {
            _catalogController.Configuration.Username = config.APIUsername;
            _catalogController.Configuration.Password = config.APIPassword;
            _catalogController.Configuration.UserAgent = config.APIUsername;
        }

        private List<HBClient.Model.Product> ConvertSystemProductToHBProduct(List<ProductVariant> productVariant, out List<string> productErrors)
        {
            productErrors = new List<string>();
            List<HBClient.Model.Product> hbProducts = new List<HBClient.Model.Product>();

            var hbConfig = _configService.GetConfigration();

            foreach (var product in productVariant)
            {
                try
                {
                    var categoryMapping = _hepsiburadaMappingService.GetCategoryMappingByCategoryId(product.ParentProduct.CategoryId);
                    if (categoryMapping == null)
                        continue;

                    var brandMapping = _hepsiburadaMappingService.GetHepsiburadaBrandMappingByBrandId(product.ParentProduct.KorgunBrandId);
                    if (brandMapping == null)
                        continue;

                    if (product.HepsiburadaAttributeMapings.Count == 0)
                        continue;

                    var attributesAndValues = new List<HBClient.Model.AttributeNameValues>();

                    List<string> processedKeys = new List<string>();
                    foreach (var mapping in product.HepsiburadaAttributeMapings)
                    {
                        if (mapping.HBAttributeId.StartsWith("EY_CUST"))
                            continue;

                        if (processedKeys.Contains(mapping.HBAttributeId))
                        {
                            var attr = attributesAndValues.Where(o => o.AttributeKey == mapping.HBAttributeId).First();
                            var attributeValue = string.IsNullOrEmpty(mapping.CustomValue) ? mapping.HBAttributeValueName : mapping.CustomValue;
                            if (attr.AttributeValue.Contains(attributeValue))
                                continue;
                            attr.AttributeValue.Add(attributeValue);
                        }
                        else
                        {
                            attributesAndValues.Add(new HBClient.Model.AttributeNameValues()
                            {
                                AttributeKey = mapping.HBAttributeId,
                                AttributeValue = new List<string>() { string.IsNullOrEmpty(mapping.CustomValue) ? mapping.HBAttributeValueName : mapping.CustomValue }
                            });
                            processedKeys.Add(mapping.HBAttributeId);
                        }
                    }


                    string sku = HepsiburadaHelper.EncodeSKU(product);
                    var skuFroMapping = HepsiburadaHelper.DecodeSKU(sku, out string xcode, out string ycode);
                    string sanitizedSKUForVariantID = HepsiburadaHelper.GetVariantId(product.ParentProduct.SKU);

                    //garanti süresi girilmemiş ise pas geç
                    int warrantyPeriod = 0;
                    var warrantyPeriodEntity = product.HepsiburadaAttributeMapings.Where(o => o.HBAttributeId == "EY_CUST_warranty_period").FirstOrDefault();

                    //default warrant period varmı
                    if (hbConfig.EnableDefaultWarrantyPeriod)
                    {
                        //olmasına rağmen ürüne girilmiş. ürüne girilen değeri baz al
                        if (warrantyPeriodEntity != null)
                        {
                            if (!Int32.TryParse(warrantyPeriodEntity.CustomValue, out warrantyPeriod))
                            {
                                throw new ProductException("Garanti süresi sayısal değer olmalıdır");
                            }
                        }
                        //ürüne ait giriş yapılmamış default değeri kullan
                        else
                        {
                            if (hbConfig.DefaultWarrantyPeriod != null && hbConfig.DefaultWarrantyPeriod <= 0)
                                throw new ProductException("Garanti süresi boş veya negatif");

                            warrantyPeriod = (int)hbConfig.DefaultWarrantyPeriod;
                        }
                    }
                    else
                    {
                        //ürüne ait değeri kullan
                        if (!Int32.TryParse(warrantyPeriodEntity.CustomValue, out warrantyPeriod))
                        {
                            throw new ProductException("Garanti süresi pozitif sayısal değer olmalı");
                        }
                    }

                    var kgdesi = "1";

                    var description = product.HepsiburadaAttributeMapings.Where(o => o.HBAttributeId == "EY_CUST_description").Select(o => o.CustomValue).FirstOrDefault() ?? product.Description;

                    description = string.IsNullOrWhiteSpace(description) ? product.ParentProduct.Name : description;

                    if (hbConfig.EnableCustomKgDs)
                        kgdesi = product.HepsiburadaAttributeMapings.Where(o => o.HBAttributeId == "EY_CUST_kg_desi").Select(o => o.CustomValue).FirstOrDefault();


                    var productName = "";
                    if (product.ProductType == (int)ProductType.Derived)
                        productName = product.GeneratedName;
                    else if (product.ProductType == (int)ProductType.Simple)
                        productName = product.ParentProduct.Name;
                    else
                        throw new Exception("Unknown product type.");

                    var barcode = "";

                    if (product.ProductVariantBarcodeMapping == null)
                    {
                        barcode = _maskedBarcodeService.GenerateBarcodeForProductVariant(product.Id);
                    }
                    else
                    {
                        barcode = product.ProductVariantBarcodeMapping.Barcode;
                    }

                    if (string.IsNullOrEmpty(barcode))
                        throw new ApplicationException($"Masked barcode can not be null. VariantID: {product.Id}");

                    var productBasedMappingForHepsiburada = product.ParentProduct.ProductBasedCategoryMappings.SingleOrDefault(o => o.Marketplace == (int)Marketplace.Hepsiburada);

                    var hbProduct = new HBClient.Model.Product()
                    {
                        Merchant = hbConfig.MerchantId,
                        CategoryId = productBasedMappingForHepsiburada == null ? categoryMapping.HBCategoryId : productBasedMappingForHepsiburada.MarketplaceCategoryId,
                        Attributes = new HBClient.Model.ProductAttributes()
                        {
                            UrunAciklamasi = description,
                            Barcode = barcode,
                            //garanti süresini arayüze çek
                            GarantiSuresi = warrantyPeriod,
                            UrunAdi = productName,
                            //her varyantın mainproduct SKU'su gönderiliyor.
                            VaryantGroupID = sanitizedSKUForVariantID,
                            Marka = brandMapping.HepsiburadaBrandName,
                            TaxVatRate = product.ParentProduct.VatRate.ToString(),
                            MerchantSku = sku,
                            Kg = kgdesi,
                            AttributesAndValues = attributesAndValues
                        }
                    };

                    foreach (var pictureURL in product.ProductPictures.OrderBy(o => o.DisplayOrder).ThenBy(o => o.DisplayOrder == null).Select(o => o.URL).Distinct())
                    {
                        if (string.IsNullOrEmpty(hbProduct.Attributes.Image1))
                        {
                            hbProduct.Attributes.Image1 = pictureURL;
                        }
                        else if (string.IsNullOrEmpty(hbProduct.Attributes.Image2))
                        {
                            hbProduct.Attributes.Image2 = pictureURL;
                        }
                        else if (string.IsNullOrEmpty(hbProduct.Attributes.Image3))
                        {
                            hbProduct.Attributes.Image3 = pictureURL;
                        }
                        else if (string.IsNullOrEmpty(hbProduct.Attributes.Image4))
                        {
                            hbProduct.Attributes.Image4 = pictureURL;
                        }
                        else if (string.IsNullOrEmpty(hbProduct.Attributes.Image5))
                        {
                            hbProduct.Attributes.Image5 = pictureURL;
                        }
                    }


                    //var mı kontrol ediliyor
                    var marketplaceSku = _marketplaceSkuService.GetMarketplaceSKU(Marketplace.Hepsiburada, product.ParentProductId);

                    //yoksa insert
                    if (marketplaceSku == null)
                    {
                        _marketplaceSkuService.Insert(new MarketplaceSKUMapping()
                        {
                            Marketplace = (int)Marketplace.Hepsiburada,
                            ProductId = product.ParentProductId,
                            SKU = skuFroMapping
                        });
                    }
                    hbProducts.Add(hbProduct);
                }
                catch (ProductException ex)
                {
                    productErrors.Add(ex.Message);
                }

            }

            return hbProducts;
        }

        private UpdateListing ConvertSystemProductToUpdateListing(ProductVariant productVariant)
        {
            var dispatchTime = productVariant.HepsiburadaAttributeMapings.Where(o => o.HBAttributeId == "EY_CUST_dispatch_time").FirstOrDefault();
            var dispatchTimeInDays = 0;
            if (dispatchTime == null)
            {
                var config = _configService.GetConfigration();

                if (!config.EnableDefautlShipmentPeriod)
                {
                    throw new ProductException("Kargoya veriliş süresi girilmemiş");
                }

                if (config.DefaultShipmentPeriod == null)
                {
                    throw new ProductException("Varsayılan kargoya veriliş süresi bulunamadı.");
                }
                dispatchTimeInDays = (int)config.DefaultShipmentPeriod;

            }
            else
            {
                if (!Int32.TryParse(dispatchTime.CustomValue, out int dispatch))
                    throw new ProductException("Kargoya veriliş süresi sayısal değer olmalıdır");


                dispatchTimeInDays = dispatch;
            }

            if (dispatchTimeInDays < 0)
                throw new ProductException("Kargoya veriliş süresi negatif değer olamaz");

            var sku = HepsiburadaHelper.EncodeSKU(productVariant);
            var stockQuantity = productVariant.StockQuantity;

            if (KorgunConfiguration.UseSafetyStock)
                stockQuantity = stockQuantity - KorgunConfiguration.SafetyStockAmount;

            return new UpdateListing()
            {
                MerchantSku = sku,
                AvailableStock = stockQuantity < 0 ? "0" : stockQuantity.ToString(),
                Price = _priceCalculationService.CalculatePriceForMarketplace(productVariant, Marketplace.Hepsiburada).SalePrice.ToString(),
                ProductName = productVariant.ParentProduct.Name,
                DispatchTime = dispatchTimeInDays.ToString(),
            };
        }
        #endregion

        #region Methods
        public ProductUpsertResult PublishProducts(List<ProductVariant> products)
        {
            var result = new ProductUpsertResult();
            var config = _configService.GetConfigration();

            ConfigureCatalogControllerAuth(config);

            var HBProductList = ConvertSystemProductToHBProduct(products, out List<string> productErrors);

            result.ErrorMessages = productErrors;

            if (HBProductList.Count == 0)
                return result;

            var response = _catalogController.ImportProductWithPOST( HBProductList);

            result.RequestId = response.Data.TrackingId;

            return result;
        }

        public ProductUpsertResult UpdateProduct(List<ProductVariant> productVariants)
        {
            var config = _configService.GetConfigration();
            var result = new ProductUpsertResult();
            ConfigureListingControllerAuth(config);

            UpdateListingRequest updateListingRequest = new UpdateListingRequest();
            updateListingRequest.Listing = new List<UpdateListing>();


            foreach (var variant in productVariants)
            {
                try
                {
                    var listing = ConvertSystemProductToUpdateListing(variant);
                    listing.CargoCompany1 = config.CargoCompany1;
                    listing.CargoCompany2 = config.CargoCompany2;
                    updateListingRequest.Listing.Add(listing);
                }
                catch (ProductException ex)
                {
                    result.ErrorMessages.Add(ex.Message);
                }
            }

            result.RequestId = _listingController.UpdateListingWithPOST(config.MerchantId, updateListingRequest).Id;

            return result;
        }

        public PublishProductResponse GetTrackingIdResultForProducts(string trackingId)
        {
            ConfigureCatalogControllerAuth(_configService.GetConfigration());

            int page = 0;
            int pageSize = 500;


            var result = _catalogController.GetTrackingStatusWithGET( trackingId, page, pageSize);

            if (result.TotalPages == page)
                return result;

            while (page != result.TotalPages - 1)
            {
                page++;

                result.Results.AddRange(_catalogController.GetTrackingStatusWithGET( trackingId, page, pageSize).Results);
            }

            return result;
        }

        public ListingUpdateResultResponse GetTrackingIdResultForProductUpdates(string inventoryUploadId)
        {
            var config = _configService.GetConfigration();

            ConfigureListingControllerAuth(config);

            return _listingController.GetInventoryUpdateResulWithGET(_configService.GetConfigration().MerchantId, inventoryUploadId);
        }

        public MertchantProductStatusResponse GetProductsStatus(List<string> skuList)
        {
            var config = _configService.GetConfigration();

            ConfigureCatalogControllerAuth(config);

            MertchantProductStatusRequest request = new MertchantProductStatusRequest();

            request.Merchant = config.MerchantId;

            request.MerchantSkuList = skuList;

            return _catalogController.GetProductStatusesWithPOST( request);
        }

        public ChangeListingStatusResponse ActivateProductVariant(string hbSku)
        {
            if (string.IsNullOrWhiteSpace(hbSku))
                throw new ArgumentNullException();

            var config = _configService.GetConfigration();

            ConfigureListingControllerAuth(config);

            return _listingController.ActivateListingStatusWithPOST(config.MerchantId, hbSku);
        }

        public List<ListingsResponse> GetAllProducts()
        {
            var pageSize = 200;
            var pageNumber = 0;
            var offSet = pageNumber * pageSize;
            var config = _configService.GetConfigration();
            var merchantId = config.MerchantId;

            ConfigureListingControllerAuth(config);

            var responseList = new List<ListingsResponse>();

            responseList.Add(_listingController.GetAllListingsWithGET(merchantId, offSet, pageSize));

            var totalPages = (int)Math.Ceiling(Convert.ToInt32(responseList.First().TotalCount) / (double)pageSize);

            while (totalPages - 1 != pageNumber)
            {
                pageNumber++;
                offSet = pageNumber * Convert.ToInt32(responseList.First());
                responseList.Add(_listingController.GetAllListingsWithGET(merchantId, offSet, pageSize));
            }

            return responseList;
        }
        #endregion
    }
}
