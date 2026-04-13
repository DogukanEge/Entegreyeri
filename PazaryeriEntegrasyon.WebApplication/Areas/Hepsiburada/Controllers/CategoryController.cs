using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HBClient.Client;
using HBClient.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.DTO;
using PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.ViewModels;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.ViewModels;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.Controllers
{
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly IMemoryCacheManager _memoryCacheManager;
        private readonly IHepsiburadaCategoryService _hepsiburadaCategoryService;
        private readonly IHepsiburadaMappingService _hepsiburadaMappingService;
        private readonly IConfigurationService<HepsiburadaConfiguration> _hepsiburadaConfigService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IProductBasedCategoryMappingService _productBasedCategoryMappingService;

        public CategoryController(ICategoryService categoryService,
                                  IMemoryCacheManager memoryCacheManager,
                                  IHepsiburadaCategoryService hepsiburadaCategoryService,
                                  IHepsiburadaMappingService hepsiburadaMappingService,
                                  IConfigurationService<HepsiburadaConfiguration> hepsiburadaConfigService,
                                  IPublishedProductService publishedProductService,
                                  IProductBasedCategoryMappingService productBasedCategoryMappingService)
        {
            _categoryService = categoryService;
            _memoryCacheManager = memoryCacheManager;
            _hepsiburadaCategoryService = hepsiburadaCategoryService;
            _hepsiburadaMappingService = hepsiburadaMappingService;
            _hepsiburadaConfigService = hepsiburadaConfigService;
            _publishedProductService = publishedProductService;
            _productBasedCategoryMappingService = productBasedCategoryMappingService;
        }

        public IActionResult Pairingsv1(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _categoryService.GetNotMappedCategoriesForHepsiburada();

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.KorgunKod == search || o.Name.Contains(search));
            }

            var hepsiburadaCategories = _memoryCacheManager.Get<List<CategoryDTO>>("hepsiburadaAllCategories");

            if (hepsiburadaCategories == null)
            {
                try
                {
                    hepsiburadaCategories = _hepsiburadaCategoryService.GetAllCategories();

                    if (hepsiburadaCategories != null)
                        if (hepsiburadaCategories.Count > 0)
                            _memoryCacheManager.Set(hepsiburadaCategories, "hepsiburadaAllCategories");
                }
                catch (Exception ex)
                {
                    return ErrorPage("Hepsiburadadan kategori bilgileri alınamadı. Lütfen daha sonra tekrar deneyiniz");
                }
            }

            HepsiburadaCategoryPairVM hepsiburadaCategoryPairVM = new HepsiburadaCategoryPairVM()
            {
                Categories = data.ToPagedList((int)pageNumber, (int)pageSize),
                HBCategoryDTOs = hepsiburadaCategories.Where(o => o.Leaf == true && o.Available == true && o.Status == "ACTIVE").ToList()
            };

            return View(hepsiburadaCategoryPairVM);
        }

        public IActionResult Pairings(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _categoryService.GetNotMappedCategoriesForHepsiburada();

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.KorgunKod == search || o.Name.Contains(search));
            }

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult Search(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return Json("Eksik veya hatalı giriş!");


            var hepsiburadaCategories = _memoryCacheManager.Get<List<CategoryDTO>>("hepsiburadaAllCategories");

            if (hepsiburadaCategories == null)
            {
                try
                {
                    hepsiburadaCategories = _hepsiburadaCategoryService.GetAllCategories();

                    if (hepsiburadaCategories != null)
                        if (hepsiburadaCategories.Count > 0)
                            _memoryCacheManager.Set(hepsiburadaCategories, "hepsiburadaAllCategories");
                }
                catch (ApiException ex)
                {
                    return Json(ex.Message);
                }
            }

            var words = category.Split(' ');
            var ar = new List<HBCategoryDTO>();


            ar.AddRange(hepsiburadaCategories.Where(o => string.Join("", o.Paths).ContainsAll(words))
                .Select(o => new HBCategoryDTO { Id = o.CategoryId, Name = string.Join("-> ", o.Paths) }).ToList());

            return Json(ar);
        }

        public IActionResult SavePairings([FromBody] List<HepsiburadaCategoryMapping> mappings)
        {
            try
            {
                foreach (var element in mappings)
                {
                    element.HBCategoryName = element.HBCategoryName.Trim();
                }

                _hepsiburadaMappingService.InsertCategoryMapping(mappings);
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
                    StatusCode = StatusCodes.Status409Conflict,
                    Value = "Eşleştirme sırasında hata oluştu"
                };
            }
        }

        public IActionResult Paired(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _hepsiburadaMappingService.GetAllCategoryMappingsAsIQuerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Category.KorgunKod == search || o.Category.Name.Contains(search));
            }

            data = data.Include(o => o.Category);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public IActionResult RemovePairing(int mappingId)
        {
            var existingMapping = _hepsiburadaMappingService.GetHepsiburadaCategoryMappingById(mappingId);

            if (existingMapping == null)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status204NoContent,
                    Value = "Eşleştirme bulunamadı."
                };
            }

            _hepsiburadaMappingService.RemoveCategoryMapping(existingMapping);

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Eşleştirme kaldırıldı"
            };

        }


        #region ProductCategory

        public IActionResult ProductCategories(int? pageNumber = 1, int? pageSize = 25,
                            string hideOutOfStock = "off", int? brandSelect = null, int? categorySelect = null,
                            string barcode = null, string sku = null)
        {
            ViewBag.HideOutOfStock = hideOutOfStock;
            var config = _hepsiburadaConfigService.GetConfigration();

            if (config == null)
                return ErrorPage("Hepsiburada konfigürasyonu bulunamadı");

            var products = _productBasedCategoryMappingService.GetNonMappedNonPublishedProductsForMarketplace(Data.Constants.Marketplace.Hepsiburada, true);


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

            var data = _productBasedCategoryMappingService.GetMappingsForMarketplace(Marketplace.Hepsiburada);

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
        #endregion
    }
}
