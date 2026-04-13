using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Messages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using OfficeOpenXml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO;
using Microsoft.AspNetCore.Http;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class YellowListController : BaseController
    {
        private readonly IYellowListService _yellowListService;
        private readonly IProductService _productService;
        private readonly INotificationService _notificationService;

        public YellowListController(IYellowListService yellowListService, IProductService productService, INotificationService notificationService)
        {
            _yellowListService = yellowListService;
            _productService = productService;
            _notificationService = notificationService;
        }

        public IActionResult Index(int? pageNumber = 1, int? pageSize = 25, string sku = null)
        {
            var data = _productService.GetAllProductsAsIQueryable();

            if (data.Count() == 0)
            {
                return View();
            }

            if (!string.IsNullOrWhiteSpace(sku))
            {
                ViewBag.FilterSKU = sku;
                data = data.Where(o => o.SKU.Contains(sku));
            }
            else
            {
                return View();
            }

            data = data.Include(o => o.ProductVariants).ThenInclude(y => y.ProductPictures).Include(o => o.Category).Include(o => o.KorgunBrand);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }
        public async Task<IActionResult> List(int? pageNumber = 1, int? pageSize = 25, string sku = null)
        {
            var data = _productService.GetAllProductsAsIQueryable();
            var yellowList = await _yellowListService.GetAllYellowListAsync();

            if (data.Count() == 0)
            {
                return View();
            }

            if (!string.IsNullOrWhiteSpace(sku))
            {
                ViewBag.FilterSKU = sku;
                data = data.Where(o => o.SKU.Contains(sku));
            }
            var variantIdList = yellowList.Select(o => o.VariantId).Distinct().ToList();
            var productIdList = yellowList.Select(o => o.ProductId).Distinct().ToList();
            data = data.Include(o => o.ProductVariants).ThenInclude(y => y.ProductPictures).Include(o => o.Category).Include(o => o.KorgunBrand);
            if (productIdList != null)
                data = data.Where(o => productIdList.Contains(o.Id));
            if (variantIdList != null)
            {
                foreach (var item in data)
                {
                    item.ProductVariants = item.ProductVariants.Where(c => variantIdList.Contains(c.Id)).ToList();
                }
            }

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }
        public async Task<IActionResult> InsertYellowList(YellowListSendAjaxModelDTO yellowListSendAjaxModelDTO)
        {
            var yellowListFromdb = await _yellowListService.GetAllYellowListAsync();

            if (yellowListSendAjaxModelDTO.VariantsId != null && yellowListSendAjaxModelDTO.VariantsId.Count > 0)
            {
                var yellowList = new List<YellowList>();
                for (int i = 0; i < yellowListSendAjaxModelDTO.VariantsId.Count; i++)
                {
                    var product = _productService.GetProductByVariantId(Convert.ToInt32(yellowListSendAjaxModelDTO.VariantsId[i]));
                    var yellowListModel = new YellowList
                    {
                        ProductId = product.ParentProductId,
                        VariantId = Convert.ToInt32(yellowListSendAjaxModelDTO.VariantsId[i]),
                        AddedDate = DateTime.Now
                    };
                    yellowList.Add(yellowListModel);
                }

                foreach (var item in yellowList)
                {
                    if (yellowListFromdb.Count > 0)
                    {
                        var existsVariant = yellowListFromdb.Where(c => c.ProductId == item.ProductId && c.VariantId == item.VariantId).FirstOrDefault();
                        if (existsVariant == null)
                            _yellowListService.InsertYellowList(item);
                    }
                    else
                    {
                        _yellowListService.InsertYellowList(item);

                    }
                }

            }

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteYellowList(YellowListSendAjaxModelDTO yellowListSendAjaxModelDTO)
        {
            var yellowListFromdb = await _yellowListService.GetAllYellowListAsync();

            if (yellowListSendAjaxModelDTO.VariantsId != null && yellowListSendAjaxModelDTO.VariantsId.Count > 0)
            {
                var yellowList = new List<YellowList>();
                for (int i = 0; i < yellowListSendAjaxModelDTO.VariantsId.Count; i++)
                {
                    var product = _productService.GetProductByVariantId(Convert.ToInt32(yellowListSendAjaxModelDTO.VariantsId[i]));
                    var yellowListModel = new YellowList
                    {
                        ProductId = product.ParentProductId,
                        VariantId = Convert.ToInt32(yellowListSendAjaxModelDTO.VariantsId[i]),
                        AddedDate = DateTime.Now
                    };
                    yellowList.Add(yellowListModel);
                }

                foreach (var item in yellowList)
                {
                    if (yellowListFromdb.Count > 0)
                    {
                        var existsVariant = yellowListFromdb.Where(c => c.ProductId == item.ProductId && c.VariantId == item.VariantId).FirstOrDefault();
                        if (existsVariant != null)
                        {
                            _yellowListService.DeleteYellowList(existsVariant);
                        }
                    }
                }

            }

            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> ExportExcelFile(IFormFile excelFile, bool isTransfer)
        {
            if (excelFile != null && excelFile.Length > 0)
            {
                #region Get Barcodes From Excel
                var fileName = Path.GetFileName(excelFile.FileName);
                var fileExtension = Path.GetExtension(fileName);

                if (fileExtension != ".xlsx" && fileExtension != ".xls")
                {
                    var errorMessage = "Dosya uzantısı desteklenmiyor. Sadece .xlsx ve .xls dosyaları kabul edilir.";
                    _notificationService.ErrorNotification(errorMessage);

                    return RedirectToAction("Index");
                }

                var barcodes = await ReadExcelColumn(excelFile);
                #endregion

                // Get Yellow List From Database
                var yellowListFromdb = await _yellowListService.GetAllYellowListAsync();

                if (isTransfer)
                {
                    if (barcodes.Count > 0)
                    {
                        var yellowList = new List<YellowList>();

                        // Add variants to yellow list
                        foreach (var barcode in barcodes)
                        {
                            var variant = _productService.GetProductVariantByBardoce(barcode);

                            if (variant != null)
                            {
                                yellowList.Add(new YellowList
                                {
                                    ProductId = variant.ParentProductId,
                                    VariantId = variant.Id,
                                    AddedDate = DateTime.Now
                                });
                            }
                        }

                        var notExistsVariants = new List<YellowList>();

                        foreach (var item in yellowList)
                        {
                            var notExistsVariant = yellowListFromdb.FirstOrDefault(c => c.ProductId == item.ProductId && c.VariantId == item.VariantId);

                            if (notExistsVariant == null)
                                notExistsVariants.Add(item);
                        }

                        if (notExistsVariants.Count > 0)
                            _yellowListService.InsertYellowLists(notExistsVariants);

                        _notificationService.SuccessNotification("Varyantlar başarıyla eklendi.");
                    }
                    else
                    {
                        _notificationService.ErrorNotification("Varyantlar bulunamadı.");
                    }
                }
                else
                {
                    if (barcodes.Count > 0)
                    {
                        var yellowList = new List<YellowList>();

                        foreach (var barcode in barcodes)
                        {
                            var variant = _productService.GetProductVariantByBardoce(barcode);

                            if (variant != null)
                            {
                                yellowList.Add(new YellowList
                                {
                                    ProductId = variant.ParentProductId,
                                    VariantId = variant.Id,
                                    AddedDate = DateTime.Now
                                });
                            }
                        }

                        var existsVariants = new List<YellowList>();

                        foreach (var item in yellowList)
                        {
                            var existsVariant = yellowListFromdb.FirstOrDefault(c => c.ProductId == item.ProductId && c.VariantId == item.VariantId);

                            if (existsVariant != null)
                                existsVariants.Add(existsVariant);

                        }

                        if (existsVariants.Count > 0)
                            _yellowListService.DeleteYellowLists(existsVariants);

                        _notificationService.SuccessNotification("Varyantlar başarıyla silindi.");
                    }
                    else
                    {
                        _notificationService.ErrorNotification("Varyantlar bulunamadı.");
                    }
                }
            }
            else
            {
                _notificationService.ErrorNotification("Lütfen dosya seçiniz.");
            }

            return RedirectToAction("Index");

        }
        public async Task<List<string>> ReadExcelColumn(IFormFile excelFile)
        {
            List<string> barcodes = new List<string>();

            using (var stream = new MemoryStream())
            {
                await excelFile.CopyToAsync(stream);
                stream.Seek(0, SeekOrigin.Begin);

                // Excel dosyasını Stream nesnesi üzerinde açma
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                using (var package = new ExcelPackage(stream))
                {
                    // Excel dosyasındaki ilk çalışma sayfasını seçme
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();

                    // Eğer sayfa bulunamazsa hata mesajı gönderme
                    if (worksheet == null)
                        return null;

                    for (int row = worksheet.Dimension.Start.Row; row <= worksheet.Dimension.End.Row; row++)
                    {
                        var cellValue = worksheet.Cells[row, 1].Value?.ToString(); // null kontrolü
                        if (!string.IsNullOrWhiteSpace(cellValue))
                            barcodes.Add(cellValue.Trim());
                    }

                    return barcodes; // örnek olarak liste içeriğini geri döndürüyoruz
                }
            }
        }
    }
}
