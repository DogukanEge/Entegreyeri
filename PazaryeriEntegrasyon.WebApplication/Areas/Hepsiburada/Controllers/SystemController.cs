using HBClient.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.Controllers
{
    public class SystemController : BaseController
    {
        private readonly IHepsiburadaProductService _hepsiburadaProductService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IMarketplaceRequestHistoryService _marketplaceRequestHistoryService;
        private readonly IHepsiburadaIntegrationService _hepsiburadaIntegrationService;

        public SystemController(IHepsiburadaProductService hepsiburadaProductService,
                                IPublishedProductService publishedProductService,
                                IMarketplaceRequestHistoryService marketplaceRequestHistoryService,
                                IHepsiburadaIntegrationService hepsiburadaIntegrationService)
        {
            _hepsiburadaProductService = hepsiburadaProductService;
            _publishedProductService = publishedProductService;
            _marketplaceRequestHistoryService = marketplaceRequestHistoryService;
            _hepsiburadaIntegrationService = hepsiburadaIntegrationService;
        }

        public JsonResult UpdateProducts()
        {
            var products = _publishedProductService.GetAll()
                           .Where(o => o.Marketplace == (int)Marketplace.Hepsiburada)
                           .Select(o => o.ProductVariant)
                           .Include(o => o.ParentProduct)
                           .ThenInclude(o => o.ProductBasedCategoryMappings)
                           .Include(o => o.ProductPictures)
                           .Include(o => o.ProductVariantBarcodeMapping)
                           .Include(o => o.HepsiburadaAttributeMapings)
                           .ToList();

            bool finishedWithoutErrors = true;
            List<ProductUpsertResult> results = new List<ProductUpsertResult>();

            foreach (var productChunks in products.SplitList(200))
            {
                string trackingId = "";

                try
                {
                    var result = _hepsiburadaProductService.PublishProducts(productChunks);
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

                        foreach (var product in productChunks)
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
                catch
                {
                    finishedWithoutErrors = false;
                }
            }

            results.Add(new ProductUpsertResult()
            {
                ErrorMessages = new List<string> { "aaq" }
            });

            if (results.Select(o => o.HasErrors).Contains(true))
            {
                finishedWithoutErrors = false;
            }

            return new JsonResult(new { })
            {
                StatusCode = finishedWithoutErrors ? StatusCodes.Status200OK : StatusCodes.Status207MultiStatus,
                Value = finishedWithoutErrors ? "Ürün güncellemeleri işlendi.<br/> Pazaryeri isteklerinden durum kontrolü sağlayabilirsiniz." : "Ürün güncellemeleri hatalarla tamamlandı.<br/> Pazaryeri isteklerinden durum kontrolü sağlayabilirsiniz."
            };
        }

        public JsonResult ImportOrdersByDate(string date = null, string beginDate = null, string endDate = null)
        {
            DateTime parsedBeginDate;
            DateTime parsedEndDate;

            if (!string.IsNullOrWhiteSpace(date))
            {
                if (!DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                {
                    return new JsonResult(new { success = false, message = "Tarih formatı hatalı. Örnek kullanım: /Hepsiburada/System/ImportOrdersByDate?date=2026-04-09" })
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    };
                }

                parsedBeginDate = parsedDate.Date;
                parsedEndDate = parsedDate.Date.AddDays(1).AddTicks(-1);
            }
            else
            {
                if (!DateTime.TryParse(beginDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedBeginDate) ||
                    !DateTime.TryParse(endDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedEndDate))
                {
                    return new JsonResult(new { success = false, message = "Tarih formatı hatalı. Örnek kullanım: /Hepsiburada/System/ImportOrdersByDate?beginDate=2026-04-09&endDate=2026-04-09T23:59:59" })
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    };
                }
            }

            var normalResult = _hepsiburadaIntegrationService.ImportOrders(parsedBeginDate, parsedEndDate);
            var shippedResult = _hepsiburadaIntegrationService.ImportShippedOrders(parsedBeginDate, parsedEndDate);
            var finishedWithoutErrors = normalResult.FinishedWithoutExceptions && shippedResult.FinishedWithoutExceptions;

            return new JsonResult(new
            {
                success = finishedWithoutErrors,
                message = $"{normalResult.AdminComment} | {shippedResult.AdminComment}",
                beginDate = parsedBeginDate.ToString("yyyy-MM-dd HH:mm:ss"),
                endDate = parsedEndDate.ToString("yyyy-MM-dd HH:mm:ss")
            })
            {
                StatusCode = finishedWithoutErrors ? StatusCodes.Status200OK : StatusCodes.Status207MultiStatus
            };
        }

        public JsonResult ImportOrdersByOrderNumbers(string orderNumbers)
        {
            if (string.IsNullOrWhiteSpace(orderNumbers))
            {
                return new JsonResult(new { success = false, message = "Order number listesi boş. Örnek kullanım: /Hepsiburada/System/ImportOrdersByOrderNumbers?orderNumbers=4648885321,4762185970" })
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
            }

            var parsedOrderNumbers = orderNumbers
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(o => o.Trim())
                .Where(o => !string.IsNullOrWhiteSpace(o))
                .Distinct()
                .ToList();

            var result = _hepsiburadaIntegrationService.ImportOrdersByOrderNumbers(parsedOrderNumbers);

            return new JsonResult(new
            {
                success = result.FinishedWithoutExceptions,
                message = result.AdminComment,
                orderNumbers = parsedOrderNumbers
            })
            {
                StatusCode = result.FinishedWithoutExceptions ? StatusCodes.Status200OK : StatusCodes.Status207MultiStatus
            };
        }
    }
}
