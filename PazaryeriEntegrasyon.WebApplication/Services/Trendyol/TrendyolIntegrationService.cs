using Newtonsoft.Json.Linq;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TrendyolClient.Client;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolIntegrationService : ITrendyolIntegrationService
    {
        #region Fields
        private readonly IProductService _productService;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly ITrendyolProductService _trendyolProductService;
        private readonly ISQLErorrLogging _sqlErrorLogging;
        private readonly IMarketplaceRequestHistoryService _marketplaceRequestHistoryService;
        private readonly IOrderService _orderService;
        private readonly ITrendyolOrderService _trendyolOrderService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IMaskedBarcodeService _maskedBarcodeService;
        #endregion

        #region Ctor
        public TrendyolIntegrationService(IProductService productService,
                                          IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                          ITrendyolProductService trendyolProductService,
                                          ISQLErorrLogging sqlErrorLogging,
                                          IMarketplaceRequestHistoryService marketplaceRequestHistoryService,
                                          IOrderService orderService,
                                          ITrendyolOrderService trendyolOrderService,
                                          IUpdateQueueService updateQueueService,
                                          IPublishedProductService publishedProductService,
                                          IMaskedBarcodeService maskedBarcodeService)
        {
            _productService = productService;
            _trendyolConfigurationService = trendyolConfigurationService;
            _trendyolProductService = trendyolProductService;
            _sqlErrorLogging = sqlErrorLogging;
            _marketplaceRequestHistoryService = marketplaceRequestHistoryService;
            _orderService = orderService;
            _trendyolOrderService = trendyolOrderService;
            _updateQueueService = updateQueueService;

            config = _trendyolConfigurationService.GetConfigration();
            _publishedProductService = publishedProductService;
            _maskedBarcodeService = maskedBarcodeService;
        }
        #endregion

        #region Properties
        private readonly TrendyolConfiguration config;
        #endregion

        #region Private
        private bool IntegrationActive()
        {
            if (config == null)
                return false;

            return config.StartIntegration;
        }

        private bool ProductIntegrationActive()
        {
            if (config == null)
                return false;

            return IntegrationActive() && config.ProductIntegration;
        }


        private Order MapTrendyolOrderToOrder(ShipmentPackageDTO shipmentPackageDTO)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            Customer customer = new Customer()
            {
                Addresses = new List<Models.Address>()
            };

            //müşteri varse çek
            Customer existingCustomer = null;


            Customer customerInKorgun = null;

            //müşteri yok yeni müşteri olacak
            if (existingCustomer == null)
            {
                //müşteri korgünde var mı ona bak
                customerInKorgun = null;

                //korgünde var
                if (customerInKorgun != null)
                {
                    customer = customerInKorgun;

                }
                //korgünde yok tamamiyle yeni müşteri
                else
                {
                    customer.TCIdentityNumber = shipmentPackageDTO.TcIdentityNumber;
                    customer.FirstName = shipmentPackageDTO.ShipmentAddress.FirstName;
                    customer.LastName = shipmentPackageDTO.ShipmentAddress.LastName;
                    customer.FullName = shipmentPackageDTO.ShipmentAddress.FirstName + " " + shipmentPackageDTO.ShipmentAddress.LastName;
                    customer.EMail = shipmentPackageDTO.CustomerEmail;
                }


                customer.Addresses.Add(new Models.Address()
                {
                    AddressLine1 = shipmentPackageDTO.ShipmentAddress.Address1,
                    AddressLine2 = shipmentPackageDTO.ShipmentAddress.Address2,
                    City = shipmentPackageDTO.ShipmentAddress.City,
                    Company = shipmentPackageDTO.ShipmentAddress.Company,
                    EMail = shipmentPackageDTO.ShipmentAddress.Email,
                    District = shipmentPackageDTO.ShipmentAddress.District,
                    Phone = shipmentPackageDTO.ShipmentAddress.Phone,
                    PostalCode = shipmentPackageDTO.ShipmentAddress.PostalCode,
                    AddressType = (int)AddressType.ShipmentAddress
                });


                customer.Addresses.Add(new Models.Address()
                {
                    AddressLine1 = shipmentPackageDTO.InvoiceAddress.Address1,
                    AddressLine2 = shipmentPackageDTO.InvoiceAddress.Address2,
                    City = shipmentPackageDTO.InvoiceAddress.City,
                    Company = shipmentPackageDTO.InvoiceAddress.Company,
                    EMail = shipmentPackageDTO.InvoiceAddress.Email,
                    District = shipmentPackageDTO.InvoiceAddress.District,
                    Phone = shipmentPackageDTO.InvoiceAddress.Phone,
                    PostalCode = shipmentPackageDTO.InvoiceAddress.PostalCode,
                    AddressType = (int)AddressType.InvoiceAddress
                });

            }

            foreach (var item in shipmentPackageDTO.Lines)
            {
                var productInSystem = _maskedBarcodeService.GetVariantByMaskedBarcode(item.Barcode);

                //sistemde kayıtlı olmayan ürün ise pas geç
                if (productInSystem == null)
                {
                    productInSystem = _productService.GetProductVariantByBardoce(item.Barcode);
                }

                if (productInSystem == null)
                    continue;

                OrderItem orderItem = new OrderItem()
                {
                    Quantity = item.Quantity ?? 0,
                    ItemPrice = item.Amount ?? decimal.Zero,
                    ItemDiscount = item.Discount,
                    ProductVariantId = productInSystem.Id
                };
                orderItems.Add(orderItem);
            }

            string cargocomp = null;
            try
            {
                if (shipmentPackageDTO.CargoTrackingNumber.ToString().Substring(0, 3) == "733")
                {
                    cargocomp = "Trendyol Express";
                }
                else if (shipmentPackageDTO.CargoTrackingNumber.ToString().Substring(0, 3) == "726")
                {
                    cargocomp = "Aras Kargo";
                }
                else if (shipmentPackageDTO.CargoTrackingNumber.ToString().Substring(0, 3) == "725")
                {
                    cargocomp = "Yurtiçi Kargo";
                }
                else if (shipmentPackageDTO.CargoTrackingNumber.ToString().Substring(0, 3) == "729")
                {
                    cargocomp = "UPS Kargo";
                }
                else if (shipmentPackageDTO.CargoTrackingNumber.ToString().Substring(0, 3) == "732")
                {
                    cargocomp = "Alternatif Teslimat";
                }
                else if (shipmentPackageDTO.CargoTrackingNumber.ToString().Substring(0, 3) == "734")
                {
                    cargocomp = "PTT Kargo";
                }
            }
            catch
            {

            }


            Order order = new Order()
            {
                Customer = existingCustomer ?? customer,
                OrderItems = orderItems,
                OrderDate = shipmentPackageDTO.OrderDate ?? new DateTime(),
                Marketplace = (int)Marketplace.Trendyol,
                TotalPrice = shipmentPackageDTO.TotalPrice ?? decimal.Zero,
                TotalDiscount = shipmentPackageDTO.TotalDiscount,
                OrderNumber = shipmentPackageDTO.OrderNumber,
                //BU NASIL OLSUN
                Status = "BAŞARILI",
                CargoTrackingCode = shipmentPackageDTO.CargoTrackingNumber.ToString(),
                CargoCompany = cargocomp,
                PackageNumber = !string.IsNullOrWhiteSpace(shipmentPackageDTO.ShipmentNumber)
                    ? shipmentPackageDTO.ShipmentNumber
                    : shipmentPackageDTO.Id.ToString()
            };

            return order;
        }
        #endregion

        #region Methods
        public RunTimeInfo CheckNewProductsForTrendyol()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!ProductIntegrationActive())
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda entegrasyon çalışmayacak.",
                    FinishedWithoutExceptions = true
                });
            }

            var inProgressCreateRequests = _marketplaceRequestHistoryService.GetInProgressNewProductRequest(Marketplace.Trendyol);
            if (inProgressCreateRequests != null && inProgressCreateRequests.Count > 0)
            {
                sw.Stop();
                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = $"{inProgressCreateRequests.Count} adet bekleyen Trendyol ürün açma isteği olduğu için yeni create isteği gönderilmedi.",
                    FinishedWithoutExceptions = true
                };
            }

            var nonPublishedProducts = _publishedProductService.GetNonPublishedProductsForMarketplace(Marketplace.Trendyol);

            //ürün aktif olmalı mı kontrol eder. açılmaması gerekiyorsa listeden çıkarır.
            foreach (var product in nonPublishedProducts)
            {
                var variantsToRemove = new List<ProductVariant>();
                foreach (var variant in product.ProductVariants)
                {
                    var publishProduct = IntegrationHelper.ShouldPublishProduct(variant, config.ActivityColumn, config.ActivityValue);
                    if (!publishProduct)
                    {
                        variantsToRemove.Add(variant);
                    }
                }

                foreach (var variant in variantsToRemove)
                {
                    product.ProductVariants.Remove(variant);
                }
            }

            List<Models.Product> productsWOVariants = new List<Models.Product>();

            foreach (var product in nonPublishedProducts)
            {
                if (product.ProductVariants.Count() == 0)
                    productsWOVariants.Add(product);
            }

            foreach (var productToRemove in productsWOVariants)
            {
                nonPublishedProducts.Remove(productToRemove);
            }

            string batchRequestId = null;

            if (nonPublishedProducts.Count == 0)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Açılmayı bekleyen ürün sayısı 0",
                    FinishedWithoutExceptions = true
                });
            }

            var errorMsgs = new List<string>();
            var finishedWitoutExceptions = true;

            var results = new List<ProductUpsertResult>();

            var productBatches = nonPublishedProducts.SplitList(200).ToList();
            var remainingBatchCount = productBatches.Count > 0 ? productBatches.Count - 1 : 0;

            foreach (var productBatch in productBatches.Take(1))
            {
                try
                {
                    var result = _trendyolProductService.CreateProducts(productBatch, out List<Models.Product> sentProducts);
                    results.Add(result);
                    batchRequestId = result.RequestId;

                    if (!string.IsNullOrWhiteSpace(batchRequestId))
                    {
                        List<MarketplaceRequestItem> requestItems = new List<MarketplaceRequestItem>();
                        foreach (var product in sentProducts)
                        {
                            foreach (var variant in product.ProductVariants)
                            {
                                requestItems.Add(new MarketplaceRequestItem()
                                {
                                    ProductId = product.Id,
                                    Result = "SIRADA",
                                    ProcessedAction = (int)ProcessedAction.CREATE_PRODUCT,
                                    ProductVariantID = variant.Id
                                });
                            }
                        };

                        MarketplaceRequestResult requestResult = new MarketplaceRequestResult()
                        {
                            RequestIDForChecks = batchRequestId,
                            CreationDate = DateTime.Now,
                            MarketPlace = (int)Marketplace.Trendyol,
                            Status = RequestStatus.IN_PROGRESS
                        };

                        requestResult.MarketplaceRequestItems = requestItems;

                        _marketplaceRequestHistoryService.InsertNewAction(requestResult);
                    }
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Trendyol
                    });
                    errorMsgs.Add($"Ürün açarken hata. Hata: {ex.ErrorContent} - Mesajı: {ex.Message}");
                    finishedWitoutExceptions = false;
                }
            }
            sw.Stop();


            if (results.Select(o => o.HasErrors).Contains(true))
            {
                finishedWitoutExceptions = false;
                var errorMessages = results.SelectMany(o => o.ErrorMessages).ToList();
                errorMessages.ForEach((msg) => errorMsgs.Add(msg));
            }

            var adminComment = finishedWitoutExceptions ? "Ürünler trendyola gönderildi" : string.Join(" - ", errorMsgs);

            if (finishedWitoutExceptions && remainingBatchCount > 0)
            {
                adminComment += $" Kalan {remainingBatchCount} batch, mevcut batch sonucu tamamlandıktan sonraki çalıştırmada gönderilecek.";
            }


            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Trendyol,
                Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = adminComment,
                FinishedWithoutExceptions = finishedWitoutExceptions
            });
        }

        public RunTimeInfo CheckProductCreateRequestForTrendyol()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();
                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda entegrasyon çalışmayacak.",
                    FinishedWithoutExceptions = true
                };
            }

            var requests = _marketplaceRequestHistoryService.GetInProgressNewProductRequest(Marketplace.Trendyol);


            if (requests == null)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Beklemede olan ürün açma isteği yok.",
                    FinishedWithoutExceptions = true
                });
            }

            if (requests.Count == 0)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Beklemede olan ürün açma isteği 0.",
                    FinishedWithoutExceptions = true
                });
            }

            var finishedWitoutExceptions = true;
            var errorMsgs = new List<string>();

            foreach (var request in requests)
            {
                try
                {
                    var resullt = _trendyolProductService.GetResult(request.RequestIDForChecks);

                    if (resullt.Items == null)
                    {
                        request.LatsCheckDate = DateTime.Now;
                        request.Status = RequestStatus.COMPLETED;
                        _marketplaceRequestHistoryService.Update(request);
                        continue;
                    }

                    if (resullt.Items.Count() == 0)
                    {
                        request.LatsCheckDate = DateTime.Now;
                        request.Status = RequestStatus.COMPLETED;
                        _marketplaceRequestHistoryService.Update(request);
                        continue;
                    }

                    MarketplaceRequestResult responseResult = new MarketplaceRequestResult();

                    if (resullt.Status == "COMPLETED")
                        request.Status = RequestStatus.COMPLETED;
                    else if (resullt.Status == "IN_PROGRESS")
                        request.Status = RequestStatus.IN_PROGRESS;
                    else
                        request.Status = RequestStatus.UNKNOWN;

                    int numberOfCompletedItems = 0;
                    //beklemede değil demekki sonuçlanmış her ürün için kontrol başla
                    foreach (var item in resullt.Items)
                    {

                        //istekte gönderilen barkodu çekme
                        var jo = JObject.Parse(item.RequestItem.ToString());
                        var barcode = jo["product"]["barcode"].ToString();

                        //bu barkoda göre ürün varyantı çekiliyor
                        var productVariant = _maskedBarcodeService.GetVariantByMaskedBarcode(barcode);

                        //hangi request itemda olduğumuzu aldık
                        var requestItem = request.MarketplaceRequestItems.Where(o => o.ProductVariantID == productVariant.Id).FirstOrDefault();

                        //başarıyla sonuçlanmış
                        if (item.Status == "SUCCESS")
                        {
                            requestItem.Result = "TAMAMLANDI";

                            if (!_publishedProductService.IsProductVariantPublished(Marketplace.Trendyol, productVariant.Id))
                            {
                                _publishedProductService.InsertPublishedProduct(new PublishedProduct()
                                {
                                    CreatedDate = request.CreationDate,
                                    Marketplace = (int)Marketplace.Trendyol,
                                    ProductId = productVariant.ParentProductId,
                                    ProductVariantId = productVariant.Id,
                                    Status = (int)PublishedProductStatus.WAITING_REVIEW
                                });
                            }

                            numberOfCompletedItems += 1;
                        }

                        else if (item.FailureReasons.Count != 0)
                        {
                            if (item.FailureReasons.First().StartsWith("Aynı barkodlu bir"))
                            {
                                if (!_publishedProductService.IsProductVariantPublished(Marketplace.Trendyol, productVariant.Id))
                                {
                                    _publishedProductService.InsertPublishedProduct(new PublishedProduct()
                                    {
                                        CreatedDate = request.CreationDate,
                                        Marketplace = (int)Marketplace.Trendyol,
                                        ProductId = productVariant.ParentProductId,
                                        ProductVariantId = productVariant.Id,
                                        Status = (int)PublishedProductStatus.WAITING_REVIEW
                                    });
                                }
                            }

                            requestItem.Result = string.Join('-', item.FailureReasons);
                            numberOfCompletedItems += 1;
                        }

                        if (numberOfCompletedItems == resullt.ItemCount)
                        {
                            request.Status = RequestStatus.COMPLETED;
                        }
                    }

                    request.LatsCheckDate = DateTime.Now;

                    _marketplaceRequestHistoryService.Update(request);

                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Trendyol
                    });

                    finishedWitoutExceptions = false;
                    errorMsgs.Add($"{request.RequestIDForChecks} numaralı istek kontrol edilirken hata oluştu. Hata: {ex.ErrorContent} - Mesaj: {ex.Message}");
                }
            }

            sw.Stop();
            var adminComment = finishedWitoutExceptions ? "Ürün açma kontrolü tamamlandı" : string.Join(" - ", errorMsgs);
            return new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Trendyol,
                Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = adminComment,
                FinishedWithoutExceptions = finishedWitoutExceptions
            };
        }

        public RunTimeInfo CheckUpdateRequestForTrendyol()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda entegrasyon çalışmayacak.",
                    FinishedWithoutExceptions = true
                });
            }

            var requests = _marketplaceRequestHistoryService.GetInProgressUpdateProductRequests(Marketplace.Trendyol);


            if (requests == null)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda entegrasyon çalışmayacak.",
                    FinishedWithoutExceptions = true
                });
            }

            var finishedWitoutExceptions = true;
            var errorMsgs = new List<string>();

            foreach (var request in requests)
            {
                try
                {
                    var resullt = _trendyolProductService.GetResult(request.RequestIDForChecks);
                    MarketplaceRequestResult responseResult = new MarketplaceRequestResult();
                    int completedItems = 0;

                    if (resullt.Items.Count == 0 && string.IsNullOrEmpty(resullt.Status))
                        request.Status = RequestStatus.UNKNOWN;

                    //beklemede değil demekki sonuçlanmış her ürün için kontrol başla
                    foreach (var item in resullt.Items)
                    {
                        //istekte gönderilen barkodu çekme
                        var jo = JObject.Parse(item.RequestItem.ToString());
                        var barcode = jo["barcode"].ToString();

                        //bu barkoda göre ürün varyantı çekiliyor
                        var productVariant = _maskedBarcodeService.GetVariantByMaskedBarcode(barcode);

                        //hangi request itemda olduğumuzu aldık
                        var requestItem = request.MarketplaceRequestItems.Where(o => o.ProductVariantID == productVariant.Id).FirstOrDefault();


                        if (item.Status == "SUCCESS")
                        {
                            completedItems++;
                            requestItem.Result = "TAMAMLANDI";
                        }
                        if (item.FailureReasons.Count != 0)
                        {
                            completedItems++;
                            requestItem.Result = string.Join(" - ", item.FailureReasons);
                        }
                    }

                    if (resullt.ItemCount == completedItems)
                        request.Status = RequestStatus.COMPLETED;

                    request.LatsCheckDate = DateTime.Now;

                    _marketplaceRequestHistoryService.Update(request);
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Trendyol
                    });

                    finishedWitoutExceptions = false;
                    errorMsgs.Add($"{request.RequestIDForChecks} numaralı istek kontrol edilirken hata oluştu. Hata: {ex.ErrorContent} - {ex.Message}");
                }
            }

            sw.Stop();
            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Trendyol,
                Operation = (int)OperationType.CHECK_REQUEST_RESULT,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                FinishedWithoutExceptions = finishedWitoutExceptions,
                AdminComment = finishedWitoutExceptions ? "Ürün güncelleme istekleri kontrol edildi." : string.Join(" - ", errorMsgs)
            });
        }

        public RunTimeInfo GetOrdersFromTrendyol()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            if (!IntegrationActive())
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda entegrasyon çalışmayacak.",
                    FinishedWithoutExceptions = true
                });
            }

            var endDate = DateTime.Now;
            var startDate = endDate.AddDays(-14);
            var lastOrderDate = _orderService.GetLastOrderDateForMarketplace(Marketplace.Trendyol);

            if (lastOrderDate != null && lastOrderDate != DateTime.MinValue)
            {
                startDate = lastOrderDate.Value.AddHours(-12);
            }

            if (startDate < endDate.AddDays(-14))
            {
                startDate = endDate.AddDays(-14);
            }

            if (startDate > endDate)
            {
                startDate = endDate;
            }

            var trendyolSearchParams = new TrendyolGetOrderParams()
            {
                Page = 0,
                Size = 50,
                StartDate = startDate,
                EndDate = endDate,
                OrderByField = OrderByField.PackageLastModifiedDate,
                OrderByDirection = OrderByDirection.DESC,
                StatusList = null
            };

            List<ShipmentPackageResponse> responses = new List<ShipmentPackageResponse>();

            ShipmentPackageResponse trendyolOrders = new ShipmentPackageResponse();

            try
            {
                trendyolOrders = _trendyolOrderService.GetOrders(trendyolSearchParams);
            }
            catch (ApiException ex)
            {
                _sqlErrorLogging.LogAPIError(new APIError()
                {
                    Date = DateTime.Now,
                    ErrorCode = ex.ErrorCode.ToString(),
                    ErrorMessage = ex.Message,
                    Source = (int)Marketplace.Trendyol
                });

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Trendyoldan siparişler alınamadı.",
                    FinishedWithoutExceptions = false,
                });
            }

            if (trendyolOrders.Content == null)
            {
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Yeni sipariş listesi content boş.",
                    FinishedWithoutExceptions = true,
                });
            }

            if (trendyolOrders.Content.Count == 0)
            {
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Yeni sipariş sayısı 0",
                    FinishedWithoutExceptions = true
                });
            }


            responses.Add(trendyolOrders);

            var finishedWitoutExceptions = true;
            var errorMsgs = new List<string>();

            //bütün sayfalar çekilinceye kadar devam et
            while (trendyolOrders.TotalPages != trendyolOrders.Page + 1)
            {
                if ((trendyolSearchParams.Page + 1) % 10 == 0)
                    Thread.Sleep(1000 * 10);

                //bir sonraki sayfayı çek
                trendyolSearchParams.Page = trendyolSearchParams.Page + 1;

                try
                {
                    trendyolOrders = _trendyolOrderService.GetOrders(trendyolSearchParams);
                    responses.Add(trendyolOrders);
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Trendyol
                    });

                    errorMsgs.Add($"Siparişler çekilirken hata oluştu. Hata: {ex.ErrorContent} - Mesaj: {ex.Message}");
                    finishedWitoutExceptions = false;
                }
            }

            //order nesnesine çevir
            List<Order> orders = new List<Order>();
            foreach (var response in responses)
            {
                foreach (var trendyolOrder in response.Content)
                {
                    orders.Add(MapTrendyolOrderToOrder(trendyolOrder));
                }
            }

            var ordersToRemove = new List<Order>();

            foreach (var order in orders)
            {
                if (_orderService.OrderExists(order.OrderNumber))
                    ordersToRemove.Add(order);
            }

            foreach (var order in ordersToRemove)
            {
                orders.Remove(order);
            }

            if (orders.Count() > 0)
            {
                _orderService.InsertOrder(orders);

            }

            var adminComment = "";

            if (finishedWitoutExceptions)
            {
                if (orders.Count() > 0)
                    adminComment = $"{orders.Count()} sayıda sipariş içeriye aktarıldı";
                else
                    adminComment = "Yeni sipariş bulunamadı";

                if (errorMsgs.Count > 0)
                    adminComment += $"\n Sipariş hataları: {string.Join(" - ", errorMsgs)}";
            }
            else
            {
                adminComment = $"Siparişler içeriye aktarılırken hata oluştu. Hata: {string.Join(" - ", errorMsgs)}";
            }


            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Trendyol,
                Operation = (int)OperationType.CHECK_FOR_ORDERS,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = adminComment,
                FinishedWithoutExceptions = finishedWitoutExceptions
            });
        }

        public RunTimeInfo ImportOrdersFromTrendyolByOrderNumbers(IEnumerable<string> orderNumbers)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            var requestedOrderNumbers = orderNumbers?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            if (requestedOrderNumbers.Count == 0)
            {
                sw.Stop();
                return new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.CHECK_FOR_ORDERS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Yeniden çekilecek sipariş numarası verilmedi.",
                    FinishedWithoutExceptions = false
                };
            }

            List<ShipmentPackageResponse> responses = new List<ShipmentPackageResponse>();
            var foundOrderNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var errorMessages = new List<string>();
            var finishedWithoutExceptions = true;

            foreach (var orderNumber in requestedOrderNumbers)
            {
                var trendyolSearchParams = new TrendyolGetOrderParams()
                {
                    Page = 0,
                    Size = 100,
                    OrderNumber = orderNumber,
                    OrderByField = OrderByField.PackageLastModifiedDate,
                    OrderByDirection = OrderByDirection.DESC
                };

                try
                {
                    var response = _trendyolOrderService.GetOrders(trendyolSearchParams);
                    if (response?.Content != null && response.Content.Count > 0)
                    {
                        responses.Add(response);
                        foreach (var item in response.Content)
                        {
                            if (!string.IsNullOrWhiteSpace(item.OrderNumber))
                            {
                                foundOrderNumbers.Add(item.OrderNumber);
                            }
                        }
                    }
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Trendyol
                    });

                    errorMessages.Add($"{orderNumber}: {ex.Message}");
                    finishedWithoutExceptions = false;
                }
            }

            List<Order> orders = new List<Order>();
            foreach (var response in responses)
            {
                foreach (var trendyolOrder in response.Content)
                {
                    orders.Add(MapTrendyolOrderToOrder(trendyolOrder));
                }
            }

            var existingOrderCount = 0;
            var ordersToInsert = new List<Order>();
            foreach (var order in orders)
            {
                if (_orderService.OrderExists(order.OrderNumber))
                {
                    existingOrderCount++;
                    continue;
                }

                ordersToInsert.Add(order);
            }

            if (ordersToInsert.Count > 0)
            {
                _orderService.InsertOrder(ordersToInsert);
            }

            var missingOrderNumbers = requestedOrderNumbers
                .Where(x => !foundOrderNumbers.Contains(x))
                .ToList();

            sw.Stop();
            var adminComment = $"{ordersToInsert.Count} sipariş yeniden aktarıldı. İstenen: {requestedOrderNumbers.Count}, bulunan: {foundOrderNumbers.Count}, mevcut olduğu için atlanan: {existingOrderCount}";

            if (missingOrderNumbers.Count > 0)
            {
                adminComment += $" | Bulunamayanlar: {string.Join(", ", missingOrderNumbers)}";
            }

            if (errorMessages.Count > 0)
            {
                adminComment += $" | Hatalar: {string.Join(" - ", errorMessages)}";
            }

            return new RunTimeInfo()
            {
                CheckedSystem = (int)Marketplace.Trendyol,
                Operation = (int)OperationType.CHECK_FOR_ORDERS,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = adminComment,
                FinishedWithoutExceptions = finishedWithoutExceptions
            };
        }

        public RunTimeInfo UpdatePriceOrStockForTrendyol()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!IntegrationActive())
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Marketplace.Trendyol,
                    Operation = (int)OperationType.APPLY_PRODUCT_UPDATES,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Ayarlar doğrultusunda entegrasyon çalışmayacak.",
                    FinishedWithoutExceptions = true
                });
            }


            //güncelleme almış bütün ürünleri listeledik
            var queue = _updateQueueService.GetDistinctQueueForMarketplace(Marketplace.Trendyol);

            var productVariantsInQueue = queue.Select(o => o.ProductVariant).ToList();

            if (productVariantsInQueue.Count == 0)
            {
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.TRENDYOL,
                    Operation = (int)OperationType.APPLY_PRODUCT_UPDATES,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    RunTimeDate = DateTime.Now,
                    FinishedWithoutExceptions = true,
                    AdminComment = "Güncelleme kuyruğunda ürün bulunamadı"
                });
            }

            var finishedWithoutExceptions = true;
            var errMsgs = new List<string>();


            var results = new List<ProductUpsertResult>();

            foreach (var chunk in productVariantsInQueue.SplitList(100))
            {
                try
                {
                    //varyantları seçip güncelle dedik
                    var result = _trendyolProductService.UpdateProductPriceAndInventory(chunk, out List<ProductVariant> sentProducts);
                    results.Add(result);

                    var batchRequestId = result.RequestId;

                    if (!string.IsNullOrWhiteSpace(batchRequestId))
                    {
                        List<MarketplaceRequestItem> requestItems = new List<MarketplaceRequestItem>();

                        foreach (var variant in sentProducts)
                        {
                            requestItems.Add(new MarketplaceRequestItem()
                            {
                                ProductId = variant.ParentProductId,
                                Result = "SIRADA",
                                ProcessedAction = (int)ProcessedAction.UPDATE_PRICE_QUANTITY,
                                ProductVariantID = variant.Id
                            });
                        }

                        MarketplaceRequestResult requestResult = new MarketplaceRequestResult()
                        {
                            RequestIDForChecks = batchRequestId,
                            CreationDate = DateTime.Now,
                            MarketPlace = (int)Marketplace.Trendyol,
                            Status = RequestStatus.IN_PROGRESS
                        };

                        //update queue dan kaldırdık
                        _updateQueueService.Remove(sentProducts.Select(o => o.Id).ToList(), Marketplace.Trendyol);
                        requestResult.MarketplaceRequestItems = requestItems;

                        _marketplaceRequestHistoryService.InsertNewAction(requestResult);
                    }
                }
                catch (ApiException ex)
                {
                    _sqlErrorLogging.LogAPIError(new APIError()
                    {
                        Date = DateTime.Now,
                        ErrorCode = ex.ErrorCode.ToString(),
                        ErrorMessage = ex.Message,
                        Source = (int)Marketplace.Trendyol,
                    });
                    finishedWithoutExceptions = false;
                    errMsgs.Add($"Ürün stok ve fiyatları güncellenirken hata oluştu. Hata: {ex.ErrorContent} - Mesaj: {ex.Message}");
                }
            }

            if (results.Select(o => o.HasErrors).Contains(true))
            {
                finishedWithoutExceptions = false;
                var errorMessages = results.SelectMany(o => o.ErrorMessages).ToList();
                errorMessages.ForEach((msg) => errMsgs.Add(msg));
            }


            sw.Stop();
            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.TRENDYOL,
                Operation = (int)OperationType.APPLY_PRODUCT_UPDATES,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                RunTimeDate = DateTime.Now,
                FinishedWithoutExceptions = finishedWithoutExceptions,
                AdminComment = finishedWithoutExceptions ? "Ürün güncellemeleri işlendi" : string.Join(" - ", errMsgs)
            });
        }
        #endregion
    }
}
