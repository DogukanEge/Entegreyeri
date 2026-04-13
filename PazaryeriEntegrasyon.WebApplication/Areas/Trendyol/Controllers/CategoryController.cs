using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.Util;
using TrendyolClient.Model;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly ITrendyolCacheManager _trendyolCacheManager;
        private readonly ITrendyolCategoryService _trendyolCategoryService;
        private readonly ITrendyolMappingServices _trendyolMappingServices;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IProductBasedCategoryMappingService _productBasedCategoryMappingService;

        public CategoryController(ICategoryService categoryService,
                                  ITrendyolCacheManager trendyolCacheManager,
                                  ITrendyolCategoryService trendyolCategoryService,
                                  ITrendyolMappingServices trendyolMappingServices,
                                  IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                  IPublishedProductService publishedProductService,
                                  IProductBasedCategoryMappingService productBasedCategoryMappingService)
        {
            _categoryService = categoryService;
            _trendyolCacheManager = trendyolCacheManager;
            _trendyolCategoryService = trendyolCategoryService;
            _trendyolMappingServices = trendyolMappingServices;
            _trendyolConfigurationService = trendyolConfigurationService;
            _publishedProductService = publishedProductService;
            _productBasedCategoryMappingService = productBasedCategoryMappingService;
        }

        public IActionResult Pairings(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _categoryService.GetNotMappedTrendyolCategories();

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.KorgunKod == search || o.Name.Contains(search));
            }

            CategoryTreeDTO trendyolCategories = _trendyolCacheManager.GetCategoryTreeDTO();

            if (trendyolCategories == null)
            {
                try
                {
                    trendyolCategories = _trendyolCategoryService.GetAllCategories();
                }
                catch (Exception ex)
                {
                    return ErrorPage("Trendyoldan kategori bilgileri alınamadı. Lütfen daha sonra tekrar deneyiniz");
                }

            }

            TrendyolCategoryPairVM trendyolCategoryPairVM = new TrendyolCategoryPairVM()
            {
                Categories = data.ToPagedList((int)pageNumber, (int)pageSize),
                TrendyolCategories = trendyolCategories.Categories.Flatten(c => c.SubCategories).ToList()
            };

            return View(trendyolCategoryPairVM);
        }

        public IActionResult Save([FromBody] List<TrendyolCategoryMapping> mappings)
        {
            try
            {
                //Arayüzden gelen boşlukları kaldırır.
                foreach (var element in mappings)
                {
                    element.TrendyolCategoryName = element.TrendyolCategoryName.Trim();
                }

                _trendyolMappingServices.InsertCategoryMapping(mappings);
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status201Created,
                    Value = "Eşleştirme başarılı"
                };
            }
            catch (Exception ex)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme sırasında hata oluştu"
                };
            }
        }

        public IActionResult Paired(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _trendyolMappingServices.GetAllCategoryMappingsAsIQuerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Category.KorgunKod == search || o.Category.Name.Contains(search));
            }

            data = data.Include(o => o.Category);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public IActionResult Remove(int mappingId, string search, int? pageNumber = 1, int? pageSize = 25)
        {
            _trendyolMappingServices.RemoveCategoryMapping(mappingId);

            return RedirectToAction("Paired", new { search = search, pageNumber = pageNumber, pageSize = pageSize });
        }

        public IActionResult ProductCategories(int? pageNumber = 1, int? pageSize = 25,
            string hideOutOfStock = "off", int? brandSelect = null, int? categorySelect = null,
            string barcode = null, string sku = null)
        {
            ViewBag.HideOutOfStock = hideOutOfStock;

            var config = _trendyolConfigurationService.GetConfigration();

            if (config == null)
                return ErrorPage("Trendyol konfigürasyonu bulunamadı");

            var products = _productBasedCategoryMappingService.GetNonMappedNonPublishedProductsForMarketplace(Data.Constants.Marketplace.Trendyol);

            pageSize = pageSize < 0 ? 1 : pageSize;
            pageNumber = pageNumber < 0 ? 1 : pageNumber;

            products = products.Include(o => o.Category);


            if (!string.IsNullOrWhiteSpace(sku))
            {
                ViewBag.FilterSKU = sku;
                products = products.Where(o => o.SKU.Contains(sku));
            }

            if (!string.IsNullOrWhiteSpace(barcode))
            {
                ViewBag.FilterBarcode = barcode;
                products = products.Where(o => o.ProductVariants.Select(q => q.Barcode).Contains(barcode));
            }

            if (brandSelect != null)
            {
                ViewBag.FilterBrand = brandSelect;
                products = products.Where(o => o.KorgunBrandId == brandSelect);
            }

            if (categorySelect != null)
            {
                ViewBag.FilterCategory = categorySelect;
                products = products.Where(o => o.CategoryId == categorySelect);
            }

            if (hideOutOfStock == "on")
                products = products.Where(o => o.ProductVariants.Select(q => q.StockQuantity).Sum() > 0);

            products = products.Include(o => o.ProductVariants).ThenInclude(o => o.ProductPictures);

            var orderedVariants = products.OrderBy(o => o.Id);

            int totalCount = products.Count();

            var productsPagedQuery = orderedVariants.Skip(Convert.ToInt32((pageNumber - 1)) * Convert.ToInt32(pageSize)).Take(Convert.ToInt32(pageSize));
          
            var productsList = productsPagedQuery.ToList();        

            return View(new StaticPagedList<Models.Product>(productsList, (int)pageNumber, (int)pageSize, totalCount));
        }


        public IActionResult PairedProductCategories(int? pageNumber = 1, int? pageSize = 25,
            string hideOutOfStock = "off", int? brandSelect = null, int? categorySelect = null,
            string barcode = null, string sku = null)
        {
            ViewBag.HideOutOfStock = hideOutOfStock;

            var data = _productBasedCategoryMappingService.GetMappingsForMarketplace(Marketplace.Trendyol);

            if (!string.IsNullOrWhiteSpace(sku))
            {
                ViewBag.FilterSKU = sku;
                data = data.Where(o => o.Product.SKU.Contains(sku));
            }

            if (!string.IsNullOrWhiteSpace(barcode))
            {
                ViewBag.FilterBarcode = barcode;
                data = data.Where(o => o.Product.ProductVariants.Select(q => q.Barcode).Contains(barcode));
            }

            if (brandSelect != null)
            {
                ViewBag.FilterBrand = brandSelect;
                data = data.Where(o => o.Product.KorgunBrandId == brandSelect);
            }

            if (categorySelect != null)
            {
                ViewBag.FilterCategory = categorySelect;
                data = data.Where(o => o.Product.CategoryId == categorySelect);
            }

            if (hideOutOfStock == "on")
                data = data.Where(o => o.Product.ProductVariants.Select(q => q.StockQuantity).Sum() > 0);

            data = data.Include(o => o.Product)
                   .ThenInclude(o => o.Category);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }
       
    }
}
