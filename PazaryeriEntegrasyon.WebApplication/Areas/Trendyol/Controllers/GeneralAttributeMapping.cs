using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.DTO;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Client;
using TrendyolClient.Model;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class GeneralAttributeMapping : BaseController
    {
        private readonly ITrendyolCacheManager _trendyolCacheManager;
        private readonly IProductService _productService;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly ITrendyolMappingServices _trendyolMappingService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly ITrendyolCategoryService _trendyolCategoryService;
        private readonly ICategoryService _categoryService;
        private readonly IMarketplaceGeneralMappingService _marketpalceGeneralMappingService;

        public GeneralAttributeMapping(ITrendyolCacheManager trendyolCacheManager,
                                       IProductService productService,
                                       IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                       ITrendyolMappingServices trendyolMappingService,
                                       IPublishedProductService publishedProductService,
                                       ITrendyolCategoryService trendyolCategoryService,
                                       ICategoryService categoryService,
                                       IMarketplaceGeneralMappingService marketpalceGeneralMappingService)
        {
            _trendyolCacheManager = trendyolCacheManager;
            _productService = productService;
            _trendyolConfigurationService = trendyolConfigurationService;
            _trendyolMappingService = trendyolMappingService;
            _publishedProductService = publishedProductService;
            _trendyolCategoryService = trendyolCategoryService;
            _categoryService = categoryService;
            _marketpalceGeneralMappingService = marketpalceGeneralMappingService;
        }


        public IActionResult ColorPairing(int categoryId, int? pageNumber = 1, int? pageSize = 25)
        {
            var config = _trendyolConfigurationService.GetConfigration();
            ViewBag.CategoryId = categoryId;

            if (config == null)
                return ErrorPage("Trendyol konfigürasyonu bulunamadı");

            var products = _publishedProductService.GetNonPublishedVariantForMarketplaceksAsIQueryable(Data.Constants.Marketplace.Trendyol);
            var mappedCategory = _trendyolMappingService.GetAllCategoryMappingsAsIQuerable().Where(o => o.CategoryId == categoryId).FirstOrDefault();

            if (mappedCategory == null)
                return ErrorPage("Kategori eşleştirmesi yapılmadan genel eşleştirme gerçekleştirilemez.");

            var XCodes = _productService.GetNotMappedDistinctXCodeDTOs(categoryId, Marketplace.Trendyol);


            var trendyolAttributes = _trendyolCacheManager.GetCategoryAttbributes(mappedCategory.TrendyolCategoryId);
            if (trendyolAttributes == null)
            {
                try
                {
                    trendyolAttributes = _trendyolCategoryService.GetCategoryAttributes(mappedCategory.TrendyolCategoryId);
                }
                catch (ApiException ex)
                {
                    return ErrorPage("Trendyol kategori bilgilerine erişilemedi. Lütfen daha sonra tekrar deneyiniz\n" + ex.ErrorContent);
                }
            }

            var renkBedenAttributes = trendyolAttributes.CategoryAttributes.Where(o => o.Attribute.Name.Contains("Renk", StringComparison.OrdinalIgnoreCase)).ToList();

            if(renkBedenAttributes.Count > 1)
            {
                return ErrorPage("Birden fazla renk özelliği bulundu!");
            }
            if(renkBedenAttributes.Count == 0)
            {
                return ErrorPage("Renk özelliği bulunamadı");
            }

            var vm = new GeneralAttributeMappingVM()
            {
                ProductXCodeDTOs = XCodes.ToPagedList((int)pageNumber, (int)pageSize),
                CategoryAttributeDTO = renkBedenAttributes.FirstOrDefault()
            };

            return View(vm);
        }

        public IActionResult SizePairing(int categoryId, int? pageNumber = 1, int? pageSize = 25)
        {
            var config = _trendyolConfigurationService.GetConfigration();
            ViewBag.CategoryId = categoryId;

            if (config == null)
                return ErrorPage("Trendyol konfigürasyonu bulunamadı");

            var products = _publishedProductService.GetNonPublishedVariantForMarketplaceksAsIQueryable(Data.Constants.Marketplace.Trendyol);
            var mappedCategory = _trendyolMappingService.GetAllCategoryMappingsAsIQuerable().Where(o => o.CategoryId == categoryId).FirstOrDefault();


            if (mappedCategory == null)
                return ErrorPage("Kategori bulunamadı");


            var YCodes = _productService.GetNotMappedDistinctYCodeDTOs(categoryId, Marketplace.Trendyol);


            var trendyolAttributes = _trendyolCacheManager.GetCategoryAttbributes(mappedCategory.TrendyolCategoryId);
            if (trendyolAttributes == null)
            {
                try
                {
                    trendyolAttributes = _trendyolCategoryService.GetCategoryAttributes(mappedCategory.TrendyolCategoryId);
                }
                catch (ApiException ex)
                {
                    return ErrorPage("Trendyol kategori bilgilerine erişilemedi. Lütfen daha sonra tekrar deneyiniz\n" + ex.ErrorContent);
                }
            }

            var renkBedenAttributes = trendyolAttributes.CategoryAttributes.Where(o => o.Attribute.Name.Contains("Beden", StringComparison.OrdinalIgnoreCase)).ToList();

            if (renkBedenAttributes.Count > 1)
            {
                return ErrorPage("Birden fazla beden özelliği bulundu!");
            }
            if (renkBedenAttributes.Count == 0)
            {
                return ErrorPage("Beden özelliği bulunamadı");
            }

            var vm = new GeneralAttributeMappingVM()
            {
                ProductYCodeDTOs = YCodes.ToPagedList((int)pageNumber, (int)pageSize),
                CategoryAttributeDTO = renkBedenAttributes.FirstOrDefault()
            };

            return View(vm);
        }

        public IActionResult Categories(int? pageNumber = 1, int? pageSize = 25)
        {
            //içerisinde bulunan bütün ürünlerin eşleştirilmesi varsa bu sayfada gözükmesin
            var categories = _trendyolMappingService.GetAllCategoryMappingsAsIQuerable()
                               .Select(o => o.Category);

            return View(categories.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult SavePairing([FromBody] List<SaveGeneralMappingDTO> mappingDTOs)
        {
            var errMsgs = new List<string>() { "<ul>" };
            var succesfullyMappedRows = new List<string>();
            bool completedWithoutErrors = true;

            foreach(var item in mappingDTOs)
            {
                if(!_marketpalceGeneralMappingService.GeneralMappingExists(Data.Constants.Marketplace.Trendyol, item.CategoryId, item.AttributeId, item.XKod, item.YKod))
                {
                    _marketpalceGeneralMappingService.Insert(new MarketplaceGeneralMapping()
                    {
                        Marketplace = Data.Constants.Marketplace.Trendyol,
                        AttributeId = item.AttributeId,
                        AttributeCustomValue = item.AttributeCustomValue,
                        AttributeName = item.AttributeName,
                        AttributeValue = item.AttributeValue,
                        CategoryId = item.CategoryId,
                        AttributeValueName = item.AttributeValueName,
                        YKod = item.YKod,
                        XKod = item.XKod,
                        XTanim = item.XTanim,
                        YTanim = item.YTanim
                    });
                    succesfullyMappedRows.Add(item.RowGuid);
                    continue;
                }

                completedWithoutErrors = false;
                errMsgs.Add($"<li>{item.YKod} {item.XKod} genel özellik eşleştirmesi zaten mevcut</li>");
            }

            errMsgs.Add("</ul>");

            var result = new SaveTrendyolAttributeMappingResultDTO()
            {
                PairedWithoutErrors = completedWithoutErrors,
                ResultHTML = completedWithoutErrors ? "Eşleştirmeler başarılı." : string.Join("", errMsgs),
                VariantRowGuid = succesfullyMappedRows
            };

            return new JsonResult(new { })
            {
                StatusCode = result.PairedWithoutErrors ? StatusCodes.Status201Created : StatusCodes.Status207MultiStatus,
                Value = result
            };
        }

        public IActionResult Paired(int categoryId, int? pageNumber = 1, int? pageSize = 25)
        {
            var model = _marketpalceGeneralMappingService.GetMarketplaceGeneralMappings(Marketplace.Trendyol)
                        .Where(o => o.CategoryId == categoryId)
                        .OrderBy(o => o.AttributeName);

            return View(model.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult Remove(int mappingId)
        {
            _marketpalceGeneralMappingService.RemoveById(mappingId);

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Başarılı"
            };
        }
    }
}
