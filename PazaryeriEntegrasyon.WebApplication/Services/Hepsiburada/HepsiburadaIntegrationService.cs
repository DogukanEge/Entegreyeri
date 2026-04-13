using HBClient.Client;
using HBClient.Model;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public class HepsiburadaIntegrationService : IHepsiburadaIntegrationService
    {
        #region Fields
        private readonly IHepsiburadaProductService _hepsiburadProductService;
        private readonly ISQLErorrLogging _sqlErrorLogging;
        private readonly IMarketplaceRequestHistoryService _marketplaceRequestHistoryService;
        private readonly IProductService _productService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IConfigurationService<HepsiburadaConfiguration> _hepsiburadaConfigService;
        private readonly IHepsiburadaOrderService _hepsiburadaOrderService;
        private readonly IOrderService _orderService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IMarketplaceSKUService _marketplaceSKUService;
        #endregion

        #region Properties
        private readonly HepsiburadaConfiguration hepsiburadaConfiguration;
        #endregion

        #region Ctor
        public HepsiburadaIntegrationService(IHepsiburadaProductService hepsiburadProductService,
                                             ISQLErorrLogging sqlErrorLogging,
                                             IMarketplaceRequestHistoryService marketplaceRequestHistoryService,
                                             IProductService productService,
                                             IUpdateQueueService updateQueueService,
                                             IConfigurationService<HepsiburadaConfiguration> hepsiburadaConfigService,
                                             IHepsiburadaOrderService hepsiburadaOrderService,
                                             IOrderService orderService,
                                             IPublishedProductService publishedProductService,
                                             IMarketplaceSKUService marketplaceSKUService)
        {
            _hepsiburadProductService = hepsiburadProductService;
            _sqlErrorLogging = sqlErrorLogging;
            _marketplaceRequestHistoryService = marketplaceRequestHistoryService;
            _productService = productService;
            _updateQueueService = updateQueueService;
            _hepsiburadaConfigService = hepsiburadaConfigService;
            _hepsiburadaOrderService = hepsiburadaOrderService;
            _orderService = orderService;
            hepsiburadaConfiguration = _hepsiburadaConfigService.GetConfigration();
            _publishedProductService = publishedProductService;
            _marketplaceSKUService = marketplaceSKUService;
        }
        #endregion

        #region Private Methods
        private bool IntegrationActive()
        {
            if (hepsiburadaConfiguration == null)
                return false;

            return hepsiburadaConfiguration.StartIntegration;
        }

        private bool ProductIntegrationActive()
        {
            if (hepsiburadaConfiguration == null)
                return false;

            return hepsiburadaConfiguration.ProductIntegration && IntegrationActive();
        }

        private RunTimeInfo ImportOrdersFromSource(Func<List<Order>> orderFetcher, string sourceLabel, DateTime? beginDate = null, DateTime? endDate = null)
        {
            var sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda siparişler içeri aktarılmayacak.",
                    FinishedWithoutExceptions = true
                });
            }

            var orders = new List<Order>();
            try
            {
                orders = orderFetcher();
            }
            catch (ApiException ex)
            {
                _sqlErrorLogging.LogAPIError(new APIError()
                {
                    Date = DateTime.Now,
                    ErrorCode = ex.ErrorCode.ToString(),
                    ErrorMessage = ex.ErrorContent
                });

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.HEPSIBURADA,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    FinishedWithoutExceptions = false,
                    AdminComment = $"{sourceLabel} siparişleri çekilirken hata oluştu. {ex.ErrorContent} - {ex.Message}"
                });
            }

            if (orders.Count == 0)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.HEPSIBURADA,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    FinishedWithoutExceptions = true,
                    AdminComment = beginDate.HasValue && endDate.HasValue
                        ? $"{beginDate:yyyy-MM-dd HH:mm} - {endDate:yyyy-MM-dd HH:mm} aralığında {sourceLabel} sipariş sayısı 0"
                        : $"{sourceLabel} sipariş sayısı 0"
                });
            }

            var existingOrders = new List<Order>();

            foreach (var order in orders)
            {
                if (_orderService.OrderExists(order.OrderNumber))
                {
                    existingOrders.Add(order);
                }
            }

            foreach (var order in existingOrders)
            {
                orders.Remove(order);
            }

            var multipleItemOrders = orders.GroupBy(o => o.OrderNumber).Select(o => o.First()).ToList();
            var duplicateOrders = new List<Order>();

            foreach (var multipleItemOrder in multipleItemOrders)
            {
                var sameOrders = orders.Where(o => o.OrderNumber == multipleItemOrder.OrderNumber).ToList();

                var orderTotal = sameOrders.Sum(o => o.TotalPrice);
                var discountTotal = sameOrders.Sum(o => o.TotalDiscount);

                var firstOrder = orders.Where(o => o.OrderNumber == multipleItemOrder.OrderNumber).FirstOrDefault();
                firstOrder.TotalPrice = orderTotal;
                firstOrder.TotalDiscount = discountTotal;

                sameOrders.Remove(firstOrder);
                sameOrders.ForEach(o => duplicateOrders.Add(o));
            }

            foreach (var duplicateOrder in duplicateOrders)
            {
                orders.Remove(duplicateOrder);
            }

            _orderService.InsertOrder(orders);

            sw.Stop();

            var importedOrderCount = orders.Count;
            var existingOrderCount = existingOrders.Count;
            var periodInfo = beginDate.HasValue && endDate.HasValue
                ? $" {beginDate:yyyy-MM-dd HH:mm} - {endDate:yyyy-MM-dd HH:mm} araligi icin"
                : string.Empty;

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.HEPSIBURADA,
                Operation = (int)OperationType.CHECK_FOR_ORDERS,
                RunTime = sw.Elapsed,
                RunTimeDate = DateTime.Now,
                FinishedWithoutExceptions = true,
                AdminComment = $"{sourceLabel} siparisleri sisteme aktarıldı.{periodInfo} Toplam gelen: {importedOrderCount + existingOrderCount}, mevcut oldugu icin atlanan: {existingOrderCount}, yeni eklenen: {importedOrderCount}"
            });
        }

        private RunTimeInfo ImportOrdersInternal(DateTime? beginDate = null, DateTime? endDate = null)
        {
            return ImportOrdersFromSource(() => _hepsiburadaOrderService.GetOrdersFromHepsiburada(beginDate, endDate), "Normal", beginDate, endDate);
        }
        #endregion

        #region Methods

        public void Start()
        {
            CheckProductCreateResults();
            CheckProductUpdateResults();
            CheckProductStatusesForActivating();
            GetOrders();
            ProcessProductUpdates();
            PublishProducts();
        }

        public RunTimeInfo PublishProducts()
        {
            var sw = new Stopwatch();
            sw.Start();

            if (!ProductIntegrationActive())
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Hepsiburada ürün entegrasonu ayarlar doğrultunda çalışmayacak",
                    FinishedWithoutExceptions = true
                });
            }

            var nonPublishedProductsQueryable = _publishedProductService.GetNonPublishedVariantForMarketplaceksAsIQueryable(Marketplace.Hepsiburada);
            var inProgressProductVariants = _marketplaceRequestHistoryService.GetInProgressPublishedProductVariantsForMarketplace(Marketplace.Hepsiburada);
            var variantsToPublish = nonPublishedProductsQueryable.Where(o => o.HepsiburadaAttributeMapings.Count() != 0)
                                    .Include(o => o.ParentProduct)
                                    .ThenInclude(o => o.ProductBasedCategoryMappings)
                                    .Include(o => o.HepsiburadaAttributeMapings)
                                    .Include(o => o.ProductPictures)
                                    .Include(o => o.ProductVariantBarcodeMapping)
                                    .Where(o => !inProgressProductVariants.Select(progress => progress.Id).Contains(o.Id))
                                    .ToList();


            variantsToPublish = variantsToPublish.GetProductsToPublish(hepsiburadaConfiguration.ActivityColumn, hepsiburadaConfiguration.ActivityValue);

            if (variantsToPublish.Count() == 0)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Açılacak ürün bulunamadı.",
                    FinishedWithoutExceptions = true
                });
            }

            var results = new List<ProductUpsertResult>();
            foreach (var chunks in variantsToPublish.SplitList<ProductVariant>(500))
            {
                string trackingId = "";

                    var result = _hepsiburadProductService.PublishProducts(chunks);
                    results.Add(result);
                    trackingId = result.RequestId;

                    if (!string.IsNullOrWhiteSpace(trackingId))
                    {
                        MarketplaceRequestResult requestResult = new MarketplaceRequestResult()
                        {
                            CreationDate = DateTime.Now,
                            MarketPlace = (int)Marketplace.Hepsiburada,
                            Status = RequestStatus.IN_PROGRESS,
                            RequestIDForChecks = trackingId
                        };

                        requestResult.MarketplaceRequestItems = new List<MarketplaceRequestItem>();

                        foreach (var product in chunks)
                        {
                            requestResult.MarketplaceRequestItems.Add(new MarketplaceRequestItem()
                            {
                                ProductVariantID = product.Id,
                                ProductId = product.ParentProductId,
                                ProcessedAction = (int)ProcessedAction.CREATE_PRODUCT,
                                Result = "İŞLEME ALINDI"
                            });
                        }

                        _marketplaceRequestHistoryService.InsertNewAction(requestResult);
                    }

            }

            sw.Stop();


            var adminComment = "";

            var finishedWithoutExceptions = true;

            if (results.Select(o => o.HasErrors).Contains(true))
            {
                finishedWithoutExceptions = false;
                var errorMessages = results.SelectMany(o => o.ErrorMessages).ToList();
                adminComment = "Ürün hatasına rastlandı.\n" + string.Join(" - ", errorMessages);
            }

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Hepsiburada,
                Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                RunTime = sw.Elapsed,
                RunTimeDate = DateTime.Now,
                AdminComment = adminComment,
                FinishedWithoutExceptions = finishedWithoutExceptions
            });
        }

        public RunTimeInfo CheckProductCreateResults()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();

                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Hepsiburada ürün açma durumunu sorgulama ayarlar doğrultusunda çalışmayacak.",
                    FinishedWithoutExceptions = true
                };
            }

            var requests = _marketplaceRequestHistoryService.GetInProgressNewProductRequest(Marketplace.Hepsiburada);
            bool finishedWitoutExceptions = true;
            List<string> adminComment = new List<string>();


            if (requests == null)
            {
                sw.Stop();

                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Bekleyen ürün açma isteği bulunamadı.",
                    FinishedWithoutExceptions = true
                };

            }

            if (requests.Count == 0)
            {
                sw.Stop();

                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Bekleyen ürün açma isteği sayısı 0.",
                    FinishedWithoutExceptions = true
                };
            }


            //durumu beklemede olan her istek 
            foreach (var request in requests)
            {
                PublishProductResponse response;

                try
                {
                    response = _hepsiburadProductService.GetTrackingIdResultForProducts(request.RequestIDForChecks);

                    var processedVariants = new List<ProductVariant>();
                    //o isteğin içerisinde gönderilmiş her ürün
                    foreach (var result in response.Results)
                    {
                        var correspondingProduct = new Models.Product();

                        string sku = HepsiburadaHelper.DecodeSKU(result.MerchantSku, out string xkod, out string ykod);

                        correspondingProduct = _marketplaceSKUService.GetProductFromSKU(sku, Marketplace.Hepsiburada);

                        if (correspondingProduct == null)
                            throw new Exception("Product not found");

                        var correspondingVariants = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod && o.YKod == ykod).ToList();
                        var correspondingVariant = correspondingVariants.FirstOrDefault();

                        if (correspondingVariants.Count > 1)
                        {
                            throw new Exception($"Product with sku: {correspondingProduct.SKU} has multiple variants with same x: {xkod} and y: {ykod} codes.");
                        }

                        var correspondingHistoryItem = request.MarketplaceRequestItems.Where(o => o.ProductVariantID == correspondingVariant.Id).FirstOrDefault();

                        if (correspondingHistoryItem == null)
                            continue;

                        //ÜRÜN AKTARIMI TAMAMLANMIŞ
                        if (result.ImportStatus == "SUCCESS")
                        {
                            string statusMsg = "";

                            foreach (var validationResult in result.ValidationResults)
                            {
                                statusMsg = statusMsg + " -- " + $"{validationResult.AttributeName} hatası: {validationResult.Message}";
                            }


                            correspondingHistoryItem.Result = !string.IsNullOrWhiteSpace(statusMsg) ? "HATALARLA TAMAMLANDI. " + statusMsg : result.ProductStatus;

                            if (!_publishedProductService.IsProductVariantPublished(Marketplace.Hepsiburada, correspondingVariant.Id))
                            {
                                _publishedProductService.InsertPublishedProduct(new PublishedProduct()
                                {
                                    CreatedDate = DateTime.Now,
                                    Marketplace = (int)Marketplace.Hepsiburada,
                                    ProductId = correspondingVariant.ParentProductId,
                                    Status = (int)PublishedProductStatus.WAITING_REVIEW,
                                    ProductVariantId = correspondingVariant.Id
                                });
                            }
                        }
                        //ÜRÜN AKTARIMI BEKLEMEDE
                        else if (result.ImportStatus == "PROCESSING")
                        {
                            correspondingHistoryItem.Result = "İŞLEMDE BEKLENİYOR";
                        }
                        //BİLİNMEYEN DURUM HATA OLUŞMUŞ?
                        else
                        {
                            var status = "";
                            var errorNumber = 1;
                            foreach (var errMessage in result.ImportMessages)
                            {
                                status = status + $"HATA({errorNumber}): {errMessage.Message} || Ciddiyet-{errMessage.Severity} -- ";
                                errorNumber++;
                            }

                            if (result.ImportMessages.Select(o => o.Message).Contains("Can not update product in matched or in catalog progress status"))
                            {
                                if (!_publishedProductService.IsProductVariantPublished(Marketplace.Hepsiburada, correspondingVariant.Id))
                                {
                                    _publishedProductService.InsertPublishedProduct(new PublishedProduct()
                                    {
                                        CreatedDate = DateTime.Now,
                                        Marketplace = (int)Marketplace.Hepsiburada,
                                        ProductId = correspondingVariant.ParentProductId,
                                        Status = (int)PublishedProductStatus.WAITING_REVIEW,
                                        ProductVariantId = correspondingVariant.Id
                                    });
                                }
                            }

                            correspondingHistoryItem.Result = "ÜRÜN İÇERİ AKTARILAMADI. " + status;
                        }

                        processedVariants.Add(correspondingVariant);
                    }

                    foreach (var unprocessedVariantId in request.MarketplaceRequestItems.Select(o => o.ProductVariantID).Except(processedVariants.Select(o => o.Id)))
                    {
                        var correspondingHistoryItem = request.MarketplaceRequestItems.Where(o => o.ProductVariantID == unprocessedVariantId).First();

                        correspondingHistoryItem.Result = "Bilinmeyen hata oluştu. Ürün dönen istekte bulunamadı. Ürün eşleştirmelerini kontrol edin";
                    }

                    RequestStatus requestStatus;

                    if (response.Results.Select(o => o.ImportStatus).Contains("PROCESSING"))
                    {
                        requestStatus = RequestStatus.IN_PROGRESS;
                    }
                    else if (response.Results.Select(o => o.ImportStatus == "SUCCESS").Count() == response.Results.Count())
                    {
                        requestStatus = RequestStatus.COMPLETED;
                    }
                    else
                        requestStatus = RequestStatus.UNKNOWN;


                    request.Status = requestStatus;
                    request.LatsCheckDate = DateTime.Now;

                    _marketplaceRequestHistoryService.Update(request);
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.ErrorContent + " - " + ex.Message,
                        Source = (int)Marketplace.Hepsiburada
                    });

                    adminComment.Add($"{request.RequestIDForChecks} numaralı istek kontrol edilirken hata oluştu. Hata: {ex.ErrorContent} - Hata Mesajı: {ex.Message}");
                    finishedWitoutExceptions = false;
                }
            }

            return new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Hepsiburada,
                Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = finishedWitoutExceptions ? "Ürün açma istekleri kontrol edildi." : string.Join(" - ", adminComment),
                FinishedWithoutExceptions = finishedWitoutExceptions
            };

        }

        public RunTimeInfo CheckProductUpdateResults()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();
                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Ayarlar doğrultusunda update durumlarını sorgulama çalışmayacak",
                    FinishedWithoutExceptions = true
                };
            }

            var requests = _marketplaceRequestHistoryService.GetInProgressUpdateProductRequests(Marketplace.Hepsiburada);
            bool finishedWitoutExceptions = true;
            List<string> adminComment = new List<string>();

            if (requests == null)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Bekleyen güncelleme isteği bulunamadı",
                    FinishedWithoutExceptions = true
                });
            }

            if (requests.Count == 0)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTime = sw.Elapsed,
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Bekleyen güncelleme isteği sayısı 0",
                    FinishedWithoutExceptions = true
                });
            }

            foreach (var request in requests)
            {
                ListingUpdateResultResponse result;

                try
                {
                    result = _hepsiburadProductService.GetTrackingIdResultForProductUpdates(request.RequestIDForChecks);

                    if (result.Status == "Done")
                    {
                        if ((result.Errors == null || result?.Errors?.Error?.Count() == 0))
                        {
                            foreach (var item in request.MarketplaceRequestItems)
                            {
                                item.Result = "TAMAMLANDI";
                                //Publishedden çek durumuna bak 
                                var product = _publishedProductService.GetPublishedProductForVariantIdAndMarketplace(item.ProductVariantID, Marketplace.Hepsiburada);

                                if (product == null)
                                {
                                    var missingProduct = _productService.GetAllProductVariantsNoTracking().Where(o => o.Id == item.ProductVariantID).FirstOrDefault();

                                    if (missingProduct == null)
                                        throw new Exception("Product not found");

                                    _publishedProductService.InsertPublishedProduct(new PublishedProduct()
                                    {
                                        ProductId = missingProduct.ParentProductId,
                                        ProductVariantId = missingProduct.Id,
                                        CreatedDate = DateTime.Now,
                                        Marketplace = (int)Marketplace.Hepsiburada,
                                        Status = (int)PublishedProductStatus.ON_SALE
                                    });

                                    continue;
                                }

                                if (product.Status != (int)PublishedProductStatus.ON_SALE)
                                {
                                    _publishedProductService.UpdatePublishedProductStatus(product, PublishedProductStatus.ON_SALE);
                                }
                            }
                        }
                        else
                        {
                            try
                            {
                            List<int> erroneousProductVariantIds = new List<int>();
                            foreach (var error in result.Errors.Error)
                            {
                                Models.Product correspondingProduct = null;

                                string sku = HepsiburadaHelper.DecodeSKU(error.MerchantSku, out string xkod, out string ykod);

                                correspondingProduct = _marketplaceSKUService.GetProductFromSKU(sku, Marketplace.Hepsiburada);

                                var correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod && o.YKod == ykod).Single();

                                if (correspondingProduct == null)
                                    throw new ArgumentNullException();

                                var correspondingHistoryItem = request.MarketplaceRequestItems.Where(o => o.ProductVariantID == correspondingVariant.Id).Single();


                                correspondingHistoryItem.Result = string.Join('-', error.Errors.Message);

                                erroneousProductVariantIds.Add(correspondingVariant.Id);
                            }

                            //sorunsuz güncellenen ürünleri hallet
                            foreach (var item in request.MarketplaceRequestItems)
                            {
                                var productVariant = _productService.GetProductVariantById(item.ProductVariantID);

                                if (!result.Errors.Error.Select(o => o.MerchantSku).Contains(HepsiburadaHelper.EncodeSKU(productVariant)))
                                    item.Result = "TAMAMLANDI";
                            }
                            }
                            catch
                            {

                            }

                        }
                        request.LatsCheckDate = DateTime.Now;
                        request.Status = RequestStatus.COMPLETED;
                    }
                    else if (result.Status == "Failed")
                    {
                        request.Status = RequestStatus.FAILED;

                        foreach (var error in result.Errors.Error)
                        {
                            Models.Product correspondingProduct = null;

                            string sku = HepsiburadaHelper.DecodeSKU(error.MerchantSku, out string xkod, out string ykod);

                            correspondingProduct = _marketplaceSKUService.GetProductFromSKU(sku, Marketplace.Hepsiburada);

                            if (correspondingProduct == null)
                                throw new ArgumentNullException();

                            ProductVariant correspondingVariant = null;

                            if (!string.IsNullOrWhiteSpace(xkod) && !string.IsNullOrWhiteSpace(ykod))
                                correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod && o.YKod == ykod).Single();

                            else if (!string.IsNullOrWhiteSpace(xkod) && string.IsNullOrWhiteSpace(ykod))
                                correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod).Single();

                            else if (string.IsNullOrWhiteSpace(xkod) && string.IsNullOrWhiteSpace(ykod))
                            {
                                if (correspondingProduct.ProductVariants.Count > 1)
                                    throw new Exception("More than one variants found while x and y codes are null or empty!");
                                correspondingVariant = correspondingProduct.ProductVariants.Single();
                            }
                            else
                                correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.YKod == ykod).Single();

                            if (correspondingProduct == null)
                                throw new ArgumentNullException();

                            var correspondingHistoryItem = request.MarketplaceRequestItems.Where(o => o.ProductVariantID == correspondingVariant.Id).Single();

                            correspondingHistoryItem.Result = string.Join('-', error.Errors.Message);
                        }

                        foreach (var item in request.MarketplaceRequestItems)
                        {
                            item.Result = "HATA OLUŞTU. ÜRÜN GÜNCELLENEMEDİ." + item.Result;
                        }
                    }

                    _marketplaceRequestHistoryService.Update(request);
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.ErrorContent + " - " + ex.Message,
                        Source = (int)Marketplace.Hepsiburada
                    });

                    adminComment.Add($"{request.RequestIDForChecks} numaralı istek kontrol edilirken hata oluştu. Hata: {ex.ErrorContent} - Hata Mesajı: {ex.Message}");
                    finishedWitoutExceptions = false;
                }
            }

            sw.Stop();

            return new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Hepsiburada,
                Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                RunTime = sw.Elapsed,
                RunTimeDate = DateTime.Now,
                AdminComment = finishedWitoutExceptions ? "Ürün güncelleme istekleri kontrol edildi." : string.Join(" - ", adminComment),
                FinishedWithoutExceptions = finishedWitoutExceptions
            };
        }

        public RunTimeInfo ProcessProductUpdates()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.APPLY_PRODUCT_UPDATES,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda ürün güncellemeleri yapılmayacak.",
                    FinishedWithoutExceptions = true
                });
            }

            //güncelleme almış bütün ürünleri listeledik
            var queue = _updateQueueService.GetDistinctQueueForMarketplace(Marketplace.Hepsiburada);

            var productVariants = _productService.GetAllProductVariants().Where(o => (queue.Select(q => q.ProductVariantId).Contains(o.Id))).Include(o => o.ParentProduct).Include(o => o.HepsiburadaAttributeMapings).ToList();

            if (queue.Count == 0)
            {
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.HEPSIBURADA,
                    Operation = (int)OperationType.APPLY_PRODUCT_UPDATES,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Güncelleme kuyruğunda ürün bulunamadı",
                    FinishedWithoutExceptions = true
                });
            }

            bool finishedWitoutExceptions = true;
            List<string> adminComment = new List<string>();

            var requestResults = new List<ProductUpsertResult>();

            //listenin fazla elamanlı olmasına karşı 200lük parçalar halinde işle
            foreach (var productVariant in productVariants.SplitList<ProductVariant>(200))
            {
                try
                {
                    var requestResult = _hepsiburadProductService.UpdateProduct(productVariant);

                    requestResults.Add(requestResult);

                    var trackingId = requestResult.RequestId;

                    var resultItems = new List<MarketplaceRequestItem>();

                    foreach (var item in productVariant)
                    {
                        resultItems.Add(new MarketplaceRequestItem()
                        {
                            ProcessedAction = (int)ProcessedAction.UPDATE_PRICE_QUANTITY,
                            ProductId = item.ParentProductId,
                            ProductVariantID = item.Id,
                            Result = "İŞLEME ALINDI",
                        });
                    }

                    var result = new MarketplaceRequestResult()
                    {
                        CreationDate = DateTime.Now,
                        MarketPlace = (int)Marketplace.Hepsiburada,
                        RequestIDForChecks = trackingId,
                        Status = RequestStatus.IN_PROGRESS,
                        MarketplaceRequestItems = resultItems
                    };

                    _marketplaceRequestHistoryService.InsertNewAction(result);

                    _updateQueueService.Remove(productVariant.Select(o => o.Id).ToList(), Marketplace.Hepsiburada);
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Hepsiburada,
                    });

                    finishedWitoutExceptions = false;
                    adminComment.Add($"Ürünler güncellenirken hata oluştu. Hata: {ex.ErrorContent} - Hata Mesajı: {ex.Message}");
                }
            }

            if (requestResults.Select(o => o.HasErrors).Contains(true))
            {
                finishedWitoutExceptions = false;
                var errorMessages = requestResults.SelectMany(o => o.ErrorMessages).ToList();
                errorMessages.ForEach((msg) => adminComment.Add(msg));
            }


            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Hepsiburada,
                Operation = (int)OperationType.APPLY_PRODUCT_UPDATES,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = finishedWitoutExceptions ? "Ürün güncellemeleri gerçekleştirildi" : string.Join(" - ", adminComment),
                FinishedWithoutExceptions = finishedWitoutExceptions
            });
        }

        public RunTimeInfo CheckProductStatusesForActivating()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Hepsiburada,
                    Operation = (int)OperationType.CHECK_READY_FOR_SALE_PRODUCTS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda ürün durumları kontrol edilmeyecek.",
                    FinishedWithoutExceptions = true
                });
            }

            var notOnSaleProducts = _publishedProductService.GetPublishedProductForMarketplaceAndStatus(Marketplace.Hepsiburada, PublishedProductStatus.WAITING_REVIEW)
                                    .Select(o => o.ProductVariant)
                                    .Include(o => o.ParentProduct)
                                    .ToList();


            var hbSKUs = new List<string>();

            notOnSaleProducts.ForEach(element => hbSKUs.Add(HepsiburadaHelper.EncodeSKU(element)));


            foreach (var chunk in hbSKUs.SplitList<string>(2000))
            {
                MertchantProductStatusResponse response = null;

                try
                {
                    response = _hepsiburadProductService.GetProductsStatus(hbSKUs);
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.ErrorContent,
                        Source = (int)Marketplace.Hepsiburada
                    });

                    return (new RunTimeInfo()
                    {
                        CheckedSystem = (int)Platform.HEPSIBURADA,
                        Operation = (int)OperationType.CHECK_READY_FOR_SALE_PRODUCTS,
                        RunTimeDate = DateTime.Now,
                        RunTime = sw.Elapsed,
                        AdminComment = $"Satışa hazır ürünler kontrol edilirken hata oluştu. {ex.ErrorContent} - {ex.Message}",
                        FinishedWithoutExceptions = false
                    });
                }

                if (response == null)
                {
                    sw.Stop();

                    return (new RunTimeInfo()
                    {
                        CheckedSystem = (int)Platform.HEPSIBURADA,
                        Operation = (int)OperationType.CHECK_READY_FOR_SALE_PRODUCTS,
                        RunTimeDate = DateTime.Now,
                        RunTime = sw.Elapsed,
                        AdminComment = "Satışa hazır ürünler kontrol edilirken hepsiburadadan dönen cevap boş.",
                        FinishedWithoutExceptions = false
                    });
                }

                foreach (var result in response.Data)
                {
                    foreach (var resultMsg in result.SkuStatusList)
                    {
                        if (resultMsg.Status == "Satışa Hazır")
                        {
                            string sku = HepsiburadaHelper.DecodeSKU(resultMsg.MerchantSku, out string xkod, out string ykod);

                            var correspondingProduct = _marketplaceSKUService.GetProductFromSKU(sku, Marketplace.Hepsiburada);

                            var correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod && o.YKod == ykod).Single();

                            var productStatus = _publishedProductService.GetPublishedProductForVariantIdAndMarketplace(correspondingVariant.Id, Marketplace.Hepsiburada);

                            if (!_updateQueueService.ExistsInQueue(Marketplace.Hepsiburada, correspondingVariant.Id) && productStatus.Status == (int)PublishedProductStatus.WAITING_REVIEW)
                            {
                                _updateQueueService.Insert(new UpdateQueue()
                                {
                                    Marketplace = (int)Marketplace.Hepsiburada,
                                    ProductVariantId = correspondingVariant.Id,
                                    ProductId = correspondingVariant.ParentProductId
                                });
                            }
                        }
                    }
                }
            }

            sw.Stop();

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.HEPSIBURADA,
                Operation = (int)OperationType.CHECK_READY_FOR_SALE_PRODUCTS,
                RunTimeDate = DateTime.Now,
                RunTime = sw.Elapsed,
                AdminComment = "Ürün açmak için durumlar kontrol edildi.",
                FinishedWithoutExceptions = true
            });
        }

        public RunTimeInfo GetOrders()
        {
            return ImportOrdersInternal();
        }

        public RunTimeInfo ImportOrders(DateTime beginDate, DateTime endDate)
        {
            return ImportOrdersInternal(beginDate, endDate);
        }

        public RunTimeInfo ImportShippedOrders(DateTime beginDate, DateTime endDate)
        {
            return ImportOrdersFromSource(() => _hepsiburadaOrderService.GetShippedOrdersFromHepsiburada(beginDate, endDate), "Kargoya verilen", beginDate, endDate);
        }

        public RunTimeInfo ImportOrdersByOrderNumbers(List<string> orderNumbers)
        {
            return ImportOrdersFromSource(() => _hepsiburadaOrderService.GetOrdersFromHepsiburadaByOrderNumbers(orderNumbers), "Sipariş numarasına göre");
        }
        #endregion
    }
}
