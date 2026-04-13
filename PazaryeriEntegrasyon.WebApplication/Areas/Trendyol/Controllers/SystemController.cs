using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class SystemController : BaseController
    {
        private static readonly string[] DeletedOrderNumbersToReimport = new[]
        {
            //"11116206545",
            //"11117650486",
            //"11117620614",
            //"11117608839",
            //"11117534623",
            //"11117463536",
            //"11117433432",
            //"11117087032",
            //"11115741519",
            "11116206545"

        };

        private readonly ITrendyolProductService _trendyolProductService;
        private readonly ITrendyolIntegrationService _trendyolIntegrationService;
        private readonly IKorgunIntegrationService _korgunIntegrationService;
        private readonly IProductService _productService;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IMaskedBarcodeService _maskedBarcodeService;

        public SystemController(ITrendyolProductService trendyolProductService,
                                ITrendyolIntegrationService trendyolIntegrationService,
                                IKorgunIntegrationService korgunIntegrationService,
                                IProductService productService,
                                IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                IPublishedProductService publishedProductService,
                                IMaskedBarcodeService maskedBarcodeService)
        {
            _trendyolProductService = trendyolProductService;
            _trendyolIntegrationService = trendyolIntegrationService;
            _korgunIntegrationService = korgunIntegrationService;
            _productService = productService;
            _trendyolConfigurationService = trendyolConfigurationService;
            _publishedProductService = publishedProductService;
            _maskedBarcodeService = maskedBarcodeService;
        }

        [HttpGet]
        [HttpPost]
        public JsonResult ReimportOrders(string orderNumbers)
        {
            var parsedOrderNumbers = (orderNumbers ?? string.Empty)
                .Split(new[] { ",", ";", "\r\n", "\n", "\r", "\t", " " }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            var result = _trendyolIntegrationService.ImportOrdersFromTrendyolByOrderNumbers(parsedOrderNumbers);

            return new JsonResult(new { })
            {
                StatusCode = result.FinishedWithoutExceptions ? StatusCodes.Status200OK : StatusCodes.Status207MultiStatus,
                Value = result.AdminComment
            };
        }

        [HttpGet]
        [HttpPost]
        public JsonResult ReimportDeletedOrders()
        {
            var result = _trendyolIntegrationService.ImportOrdersFromTrendyolByOrderNumbers(DeletedOrderNumbersToReimport);
            var orderNumbers = string.Join(", ", DeletedOrderNumbersToReimport);

            return new JsonResult(new { })
            {
                StatusCode = result.FinishedWithoutExceptions ? StatusCodes.Status200OK : StatusCodes.Status207MultiStatus,
                Value = $"{result.AdminComment} | Hedef siparişler: {orderNumbers}"
            };
        }

        [HttpGet]
        [HttpPost]
        public JsonResult ReimportDeletedOrdersAndProcess()
        {
            var reimportResult = _trendyolIntegrationService.ImportOrdersFromTrendyolByOrderNumbers(DeletedOrderNumbersToReimport);
         //   var processResult = _korgunIntegrationService.ProcessOrders();
           // var orderNumbers = string.Join(", ", DeletedOrderNumbersToReimport);
           // var finishedWithoutExceptions = reimportResult.FinishedWithoutExceptions && processResult.FinishedWithoutExceptions;

            return new JsonResult(new { })
            //{
            //    StatusCode = finishedWithoutExceptions ? StatusCodes.Status200OK : StatusCodes.Status207MultiStatus,
            //    Value = $"Reimport: {reimportResult.AdminComment} | Korgun: {processResult.AdminComment} | Hedef siparişler: {orderNumbers}"
            //}
        ;
        }

        public string CreateExcelForUnApprovedProducts()
        {
            var products = _trendyolProductService.GetProducts();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("onaylanmayanUrunler");
                var currentRow = 1;
                worksheet.Cell(currentRow, 1).Value = "Barkod";

                foreach (var product in products.Where(o => o.Approved == false))
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = product.Barcode;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();


                    return Convert.ToBase64String(content);
                }
            }
        }

        public string FetchAndReportPublishedProducts()
        {
            var config = _trendyolConfigurationService.GetConfigration();
            var products = _trendyolProductService.GetProducts();

            List<PublishedProduct> productsToAdd = new List<PublishedProduct>();

            var sistemdekiProducstVars = new List<ProductVariant>();

            var sistemdeOlmayanTrendyolProducts = new List<TrendyolClient.Model.Product>();

            foreach (var product in products)
            {
                var productVar = _productService.GetAllProductVariantsNoTracking()
                                .Where(o => o.Barcode == product.Barcode)
                                .Include(o => o.ParentProduct)
                                .Include(o => o.ProductVariantBarcodeMapping)
                                .FirstOrDefault();

                if (productVar != null)
                {
                    sistemdekiProducstVars.Add(productVar);


                    if (_publishedProductService.IsProductVariantPublished(Marketplace.Trendyol, productVar.Id))
                        continue;

                    productsToAdd.Add(new PublishedProduct()
                    {
                        ProductId = productVar.ParentProductId,
                        ProductVariantId = productVar.Id,
                        CreatedDate = product.CreateDateTime ?? DateTime.Now,
                        Marketplace = (int)Marketplace.Trendyol,
                        Status = (int)PublishedProductStatus.WAITING_REVIEW
                    });

                    if (productVar.ProductVariantBarcodeMapping != null && productVar.ProductVariantBarcodeMapping.Barcode != product.Barcode)
                        throw new Exception("Product has different barcode!");

                    productVar.ProductVariantBarcodeMapping = new ProductVariantBarcodeMapping()
                    {
                        Barcode = product.Barcode
                    };
                }
                else
                {
                    sistemdeOlmayanTrendyolProducts.Add(product);

                }
            }

            _publishedProductService.InsertPublishedProducts(productsToAdd);
            _productService.UpdateProductVariant(sistemdekiProducstVars);

            using(var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add($"report");
                var currentRow = 1;
                worksheet.Cell(currentRow, 1).Value = "Başarılı Ürünler";
                worksheet.Cell(currentRow, 2).Value = "Başarısız Ürünler";


                foreach (var product in sistemdekiProducstVars)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value =$"{product.Barcode} || {product.ParentProduct.SKU} || {product.ParentProduct.Name}" ;
                }

                currentRow = 1;
                foreach(var product in sistemdeOlmayanTrendyolProducts)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 2).Value = $"{product.Barcode} || {product.StockCode} || {product.Title}";
                }


                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return Convert.ToBase64String(content);
                }
            }

        }

        public JsonResult DeleteUnApprovedProducts()
        {
            var products = _trendyolProductService.GetProducts();

            var deletedPublishedProducts = new List<ProductVariant>();

            var count = products.Count(o => o.Approved == false);

            foreach (var product in products.Where(o => o.Approved == false))
            {
                var productVariant = _productService.GetProductVariantByBardoce(product.Barcode);

                if (productVariant == null)
                {
                    productVariant = _maskedBarcodeService.GetVariantByMaskedBarcode(product.Barcode);
                }

                if (productVariant == null)
                    continue;

                _publishedProductService.RemovePublishedProduct(productVariant.Id, Data.Constants.Marketplace.Trendyol);

                deletedPublishedProducts.Add(productVariant);
            }

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Onaylanmayan ürünler EntegreYerinden kaldırıldı."
            };
        }

        public JsonResult GetPublishedProducts()
        {
            var config = _trendyolConfigurationService.GetConfigration();

            if (config == null)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status424FailedDependency,
                    Value = "Trendyol ayarları bulunamadığından ürünler içeri aktarılamadı!"
                };

            if (string.IsNullOrEmpty(config.APIPassword) || string.IsNullOrEmpty(config.APIUsername) || config.SupplierId == 0)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status424FailedDependency,
                    Value = "Trendyol API bilgileri eksik olduğundan ürünler içeri aktarılamadı!"
                };

            var products = _trendyolProductService.GetProducts();

            List<PublishedProduct> productsToAdd = new List<PublishedProduct>();

            var sistemdekiProducstVars = new List<ProductVariant>();

            var sistemdeOlmayanBarkodlar = new List<string>();

            foreach (var product in products)
            {
                var productVar = _productService.GetProductVariantByBardoce(product.Barcode);

                if (productVar != null)
                {
                    sistemdekiProducstVars.Add(productVar);


                    if (_publishedProductService.IsProductVariantPublished(Marketplace.Trendyol, productVar.Id))
                        continue;

                    productsToAdd.Add(new PublishedProduct()
                    {
                        ProductId = productVar.ParentProductId,
                        ProductVariantId = productVar.Id,
                        CreatedDate = product.CreateDateTime ?? DateTime.Now,
                        Marketplace = (int)Marketplace.Trendyol,
                        Status = (int)PublishedProductStatus.WAITING_REVIEW
                    });

                    productVar.ProductVariantBarcodeMapping = new ProductVariantBarcodeMapping()
                    {
                        Barcode = product.Barcode
                    };
                }
                else
                {
                    sistemdeOlmayanBarkodlar.Add(product.Barcode);

                }
            }

            _publishedProductService.InsertPublishedProducts(productsToAdd);

            _productService.UpdateProductVariant(sistemdekiProducstVars);

            if (sistemdeOlmayanBarkodlar.Count == 0)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status200OK,
                    Value = $"{sistemdekiProducstVars} sayıda ürün sisteme eklendi"
                };
            }
            else
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status201Created,
                    Value = $"{sistemdeOlmayanBarkodlar.Count} kadar ürün sistemde bulunamadığından içeriye alınamadı."
                };
            }
        }
    }
}
