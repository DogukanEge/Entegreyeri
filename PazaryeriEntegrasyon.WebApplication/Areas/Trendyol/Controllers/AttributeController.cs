using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.DTO;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using TrendyolClient.Client;
using TrendyolClient.Model;
using X.PagedList;
using PazaryeriEntegrasyon.WebApplication.Util;


namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class AttributeController : BaseController
    {
        private readonly IProductService _productService;
        private readonly ITrendyolMappingServices _trendyolMappingServices;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly ITrendyolCacheManager _trendyolCacheManager;
        private readonly ITrendyolCategoryService _trendyolCategoryService;
        private readonly IPublishedProductService _publishedProductService;

        public AttributeController(IProductService productService,
                                   ITrendyolMappingServices trendyolMappingServices,
                                   IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                   ITrendyolCacheManager trendyolCacheManager,
                                   ITrendyolCategoryService trendyolCategoryService,
                                   IPublishedProductService publishedProductService)
        {
            _productService = productService;
            _trendyolMappingServices = trendyolMappingServices;
            _trendyolConfigurationService = trendyolConfigurationService;
            _trendyolCacheManager = trendyolCacheManager;
            _trendyolCategoryService = trendyolCategoryService;
            _publishedProductService = publishedProductService;
        }


        //allah affetsin çok kötü kod
        public IActionResult Pairings(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            //ürünlerin çekilmesi
            var products = _productService.GetAllProductsAsIQueryable();

            pageSize = pageSize < 0 ? 1 : pageSize;
            pageNumber = pageNumber < 0 ? 1 : pageNumber;


            products = products.Include(o => o.ProductVariants);
            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                products = products.Where(o => o.SKU == search || o.Name.Contains(search));
            }


            //eşleştirme yapılmış kategorilerin çekilmesi
            var mappedCategories = _trendyolMappingServices.GetAllCategoryMappings();

            //sadece kategori eşleştirmesi yapılmış kategorilere ait ürünlerin filtrelenmesi
            products = products.Where(o => mappedCategories.Select(map => map.CategoryId).Contains(o.CategoryId));

            products = products.Include(o => o.ProductVariants).ThenInclude(y => y.TrendyolAttributeMappings);

            var config = _trendyolConfigurationService.GetConfigration();
            var columnToCheck = config.ActivityColumn;
            var flagValue = config.ActivityValue;

            if (columnToCheck == KorgunOzelKod.OzelKod1)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod1 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod2)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod2 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod3)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod3 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod4)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod4 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod5)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod5 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod6)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod6 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod7)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod7 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod8)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod8 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod9)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod9 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod10)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod10 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod11)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod11 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod12)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod12 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod13)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod13 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod14)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod14 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod15)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod15 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod16)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod16 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod17)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod17 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod18)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod18 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod19)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod19 == flagValue));

            else if (columnToCheck == KorgunOzelKod.OzelKod20)
                products = products.Where(o => o.ProductVariants.Any(v => v.OzKod20 == flagValue));



            int totalCount = products.Count();

            products = products.Skip(Convert.ToInt32((pageNumber - 1)) * Convert.ToInt32(pageSize)).Take(Convert.ToInt32(pageSize));

            var productList = products.ToList();

            List<TrendyolProductAttributeMappingDTO> trendyolProductAttributeMappingDTOs = new List<TrendyolProductAttributeMappingDTO>();

            //kategori attributeları bu listede tutulacak
            //kötü bir cache
            List<CategoryDTO> categoryDTOs = new List<CategoryDTO>();

            foreach (var product in productList)
            {
                //ürüne ait kategori eşleştirme
                var productTrendyolCategory = _trendyolMappingServices.GetCategoryMappingForProduct(product.Id);
                CategoryDTO trendyolAttributes = new CategoryDTO();

                //bu kategoriye ait bilgiler daha önce çekilmiş listeden geri al
                if (categoryDTOs.Select(o => o.Id).Contains(productTrendyolCategory.TrendyolCategoryId))
                    trendyolAttributes = categoryDTOs.Where(o => o.Id == productTrendyolCategory.TrendyolCategoryId).FirstOrDefault();
                //kategoriye ait bilgiler daha önce çekilmemiş çekip listeye ekle
                else
                {
                    trendyolAttributes = _trendyolCacheManager.GetCategoryAttbributes(productTrendyolCategory.TrendyolCategoryId);
                    if (trendyolAttributes == null)
                    {
                        try
                        {
                            trendyolAttributes = _trendyolCategoryService.GetCategoryAttributes(productTrendyolCategory.TrendyolCategoryId);
                        }
                        catch (Exception ex)
                        {
                            return ErrorPage("Trendyol kategori bilgilerine erişilemedi. Lütfen daha sonra tekrar deneyiniz");
                        }

                    }
                    categoryDTOs.Add(trendyolAttributes);
                }


                List<TrendyolAttributeMappingDTO> trendyolAttributeMappingDTOs = new List<TrendyolAttributeMappingDTO>();

                //daha önce yapılan eşleştirmelerin veritabanından çıkarılması.
                foreach (var variant in product.ProductVariants.Where(o => o.TrendyolAttributeMappings.Count != 0))
                {
                    var existingMappingsIds = variant.TrendyolAttributeMappings.Select(o => o.AttributeId);

                    CategoryDTO tempCategoryDTO = trendyolAttributes.Clone(trendyolAttributes);

                    tempCategoryDTO.CategoryAttributes.RemoveAll(q => existingMappingsIds.Contains((long)q.Attribute.Id));

                    trendyolAttributeMappingDTOs.Add(new TrendyolAttributeMappingDTO()
                    {
                        CategoryDTO = tempCategoryDTO,
                        ProductVariant = variant,
                        HasProcessedAttributes = true
                    });
                }

                //eşleştirme yapılmamış değerlerin atanması
                foreach (var variant in product.ProductVariants.Where(o => o.TrendyolAttributeMappings.Count == 0))
                {
                    trendyolAttributeMappingDTOs.Add(new TrendyolAttributeMappingDTO()
                    {
                        CategoryDTO = trendyolAttributes,
                        ProductVariant = variant,
                        HasProcessedAttributes = false
                    });
                }

                trendyolProductAttributeMappingDTOs.Add(new TrendyolProductAttributeMappingDTO()
                {
                    Product = product,
                    TrendyolAttributeMappingDTOs = trendyolAttributeMappingDTOs,
                    TrendyolCategoryMapping = productTrendyolCategory
                });
            }

            return View(new StaticPagedList<TrendyolProductAttributeMappingDTO>(trendyolProductAttributeMappingDTOs, (int)pageNumber, (int)pageSize, totalCount));
        }

        public IActionResult Pairingsv2(int? pageNumber = 1, int? pageSize = 25,
            string hideOutOfStock = "off", int? brandSelect = null, int? categorySelect = null,
            string barcode = null, string sku = null)
        {
            ViewBag.HideOutOfStock = hideOutOfStock;

            var config = _trendyolConfigurationService.GetConfigration();

            if (config == null)
                return ErrorPage("Trendyol konfigürasyonu bulunamadı");

            var products = _publishedProductService.GetNonPublishedVariantForMarketplaceksAsIQueryable(Data.Constants.Marketplace.Trendyol);

            pageSize = pageSize < 0 ? 1 : pageSize;
            pageNumber = pageNumber < 0 ? 1 : pageNumber;

            products = products.Include(o => o.ParentProduct).ThenInclude(o => o.Category);


            if (!string.IsNullOrWhiteSpace(sku))
            {
                ViewBag.FilterSKU = sku;
                products = products.Where(o => o.ParentProduct.SKU.Contains(sku));
            }

            if (!string.IsNullOrWhiteSpace(barcode))
            {
                ViewBag.FilterBarcode = barcode;
                products = products.Where(o => o.Barcode == barcode);
            }

            if (brandSelect != null)
            {
                ViewBag.FilterBrand = brandSelect;
                products = products.Where(o => o.ParentProduct.KorgunBrandId == brandSelect);
            }

            if (categorySelect != null)
            {
                ViewBag.FilterCategory = categorySelect;
                products = products.Where(o => o.ParentProduct.CategoryId == categorySelect);
            }


            //eşleştirme yapılmış kategorilerin çekilmesi
            var mappedCategories = _trendyolMappingServices.GetAllCategoryMappingsAsIQuerable().ToList();

            //sadece kategori eşleştirmesi yapılmış kategorilere ait ürünlerin filtrelenmesi
            products = products.Where(o => mappedCategories.Select(map => map.CategoryId).Contains(o.ParentProduct.CategoryId));

            if (hideOutOfStock == "on")
                products = products.Where(o => o.StockQuantity > 0);

            products.GetProductsToPublishQuery(config.ActivityColumn, config.ActivityValue);

            products = products.Include(o => o.ParentProduct)
                               .ThenInclude(o => o.ProductBasedCategoryMappings)
                               .Include(o => o.ProductPictures);

            var orderedVariants = products.OrderBy(o => o.ParentProductId);

            int totalCount = products.Count();

            var variants = orderedVariants.Skip(Convert.ToInt32((pageNumber - 1)) * Convert.ToInt32(pageSize)).Take(Convert.ToInt32(pageSize));

            variants = variants.Include(o => o.TrendyolAttributeMappings);

            var variantsList = variants.ToList();        

            var vm = new List<TrendyolAttributePairingsVM2>();

            foreach (var variant in variants)
            {
                var productBasedCategory = variant.ParentProduct.ProductBasedCategoryMappings.Where(o => o.Marketplace == (int)Marketplace.Trendyol);

                if (productBasedCategory.Any())
                {
                    CategoryDTO trendyolAttributes = new CategoryDTO();

                    var productTrendyolCategory = productBasedCategory.Single();

                    trendyolAttributes = _trendyolCacheManager.GetCategoryAttbributes(productTrendyolCategory.MarketplaceCategoryId);
                    if (trendyolAttributes == null)
                    {
                        try
                        {
                            trendyolAttributes = _trendyolCategoryService.GetCategoryAttributes(productTrendyolCategory.MarketplaceCategoryId);
                        }
                        catch (ApiException ex)
                        {
                            return ErrorPage("Trendyol kategori bilgilerine erişilemedi. Lütfen daha sonra tekrar deneyiniz\n" + ex.ErrorContent);
                        }
                    }

                    var existingMappingsIds = variant.TrendyolAttributeMappings.Select(o => o.AttributeId);

                    CategoryDTO tempCategoryDTO = trendyolAttributes.Clone(trendyolAttributes);

                    tempCategoryDTO.CategoryAttributes.RemoveAll(q => existingMappingsIds.Contains((long)q.Attribute.Id));


                    vm.Add(new TrendyolAttributePairingsVM2()
                    {
                        CategoryDTO = tempCategoryDTO,
                        ProductVariant = variant,
                        TrendyolCategoryMapping = new TrendyolCategoryMapping() 
                        {
                            Category = new Category()
                            {
                                KorgunKod = "UBAZLI",
                                Name = $"ÜB-{productBasedCategory.Single().MarketplaceCategoryName}"
                            },
                            TrendyolCategoryName = $"{productBasedCategory.Single().MarketplaceCategoryName}*",
                            TrendyolCategoryId = productBasedCategory.Single().MarketplaceCategoryId                            
                        },
                        HasProcessedAttributes = variant.TrendyolAttributeMappings.Count != 0
                    });

                }
                else
                {
                    var productTrendyolCategory = _trendyolMappingServices.GetCategoryMappingForProduct(variant.ParentProductId);
                    CategoryDTO trendyolAttributes = new CategoryDTO();

                    trendyolAttributes = _trendyolCacheManager.GetCategoryAttbributes(productTrendyolCategory.TrendyolCategoryId);
                    if (trendyolAttributes == null)
                    {
                        try
                        {
                            trendyolAttributes = _trendyolCategoryService.GetCategoryAttributes(productTrendyolCategory.TrendyolCategoryId);
                        }
                        catch (ApiException ex)
                        {
                            return ErrorPage("Trendyol kategori bilgilerine erişilemedi. Lütfen daha sonra tekrar deneyiniz\n" + ex.ErrorContent);
                        }
                    }

                    var existingMappingsIds = variant.TrendyolAttributeMappings.Select(o => o.AttributeId);

                    CategoryDTO tempCategoryDTO = trendyolAttributes.Clone(trendyolAttributes);

                    tempCategoryDTO.CategoryAttributes.RemoveAll(q => existingMappingsIds.Contains((long)q.Attribute.Id));


                    vm.Add(new TrendyolAttributePairingsVM2()
                    {
                        CategoryDTO = tempCategoryDTO,
                        ProductVariant = variant,
                        TrendyolCategoryMapping = productTrendyolCategory,
                        HasProcessedAttributes = variant.TrendyolAttributeMappings.Count != 0
                    });
                }
            }

            return View(new StaticPagedList<TrendyolAttributePairingsVM2>(vm, (int)pageNumber, (int)pageSize, totalCount));
        }

        public IActionResult Save([FromBody] List<TrendyolAttributeMapping> mappings)
        {
            if (mappings == null)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirilecek değerler alınamadı",
                };

            if (mappings.Count == 0)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme yapmadınız!"
                };


            try
            {
                _trendyolMappingServices.InsertAttributeMapping(mappings);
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
                    Value = "Eşleştirme sırasında hata oluştu!" + ex.Message
                };
            }
        }

        public IActionResult Savev2([FromBody] List<SaveTrendyolAttributeMappingDTO> mappings)
        {
            SaveTrendyolAttributeMappingResultDTO result = new SaveTrendyolAttributeMappingResultDTO();

            List<string> errorMsgHTML = new List<string>();
            errorMsgHTML.Add("<ul>");
            foreach (var mapping in mappings)
            {
                if (mapping.ForcePublish ?? false)
                {
                    var existingMapping = _trendyolMappingServices.AttributeExistsForVariant(mapping.ProductVariantId, mapping.AttributeId);
                    if (existingMapping)
                    {
                        errorMsgHTML.Add($"<li>{mapping.ProductBarcode} barkodlu ürünün {mapping.AttributeName} özelliği zaten mevcut.</li>");
                        continue;
                    }
                    var trendyolattributeMapping = new TrendyolAttributeMapping
                    {
                        AttributeId = mapping.AttributeId,
                        AttributeName = mapping.AttributeName,
                        AttributeValueId = mapping.AttributeValueId,
                        AttributeValueName = mapping.AttributeValueName,
                        CustomValue = mapping.CustomValue,
                        ProductVariantId = mapping.ProductVariantId,
                        ProductId = mapping.ProductId,
                        ForcePublish = mapping.ForcePublish
                    };
                    _trendyolMappingServices.InsertAttributeMapping(trendyolattributeMapping);
                    result.VariantRowGuid.Add(mapping.PairGuid);
                }
                else
                {
                    var existingMapping = _trendyolMappingServices.AttributeExistsForVariant(mapping.ProductVariantId, mapping.AttributeId);
                    if (existingMapping)
                    {
                        errorMsgHTML.Add($"<li>{mapping.ProductBarcode} barkodlu ürünün {mapping.AttributeName} özelliği zaten mevcut.</li>");
                        continue;
                    }

                    var trendyolattributeMapping = new TrendyolAttributeMapping
                    {
                        AttributeId = mapping.AttributeId,
                        AttributeName = mapping.AttributeName,
                        AttributeValueId = mapping.AttributeValueId,
                        AttributeValueName = mapping.AttributeValueName,
                        CustomValue = mapping.CustomValue,
                        ProductVariantId = mapping.ProductVariantId,
                        ProductId = mapping.ProductId
                    };

                    _trendyolMappingServices.InsertAttributeMapping(trendyolattributeMapping);
                    result.VariantRowGuid.Add(mapping.PairGuid);
                }       
            }

            errorMsgHTML.Add("</ul>");

            result.PairedWithoutErrors = result.VariantRowGuid.Count == mappings.Count;
            result.ResultHTML = result.PairedWithoutErrors ? "Başarılı" : string.Join("", errorMsgHTML);

            result.VariantRowGuid = result.VariantRowGuid.Distinct().ToList();
            return new JsonResult(new { })
            {
                StatusCode = result.PairedWithoutErrors ? StatusCodes.Status201Created : StatusCodes.Status207MultiStatus,
                Value = result
            };
        }

        public IActionResult Paired(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            //OPTİMİZE ET BUNU THENINCLUDE İFADESİNDE FİLTRELEME YAPILAMIYOR
            //PRODUCT VARYANTININ HERHANGİBİRİSİNDE EŞLEŞTİRME VARSA KOMPLE ÇEKİYOR TÜM VARYANTLARI FİLTRELEME ARAYÜZDE
            //5.0 PREVİEWDA VAR?
            var data = _productService.GetAllProductsAsIQueryable()
                .Include(o => o.ProductVariants)
                .ThenInclude(y => y.TrendyolAttributeMappings)
                .Include(o => o.ProductVariants)
                .Where(o => o.ProductVariants.Any(v => v.TrendyolAttributeMappings.Count > 0));

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Name.Contains(search) || o.SKU == search);
            }


            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult Remove(int mappingId)
        {
            var existingMapping = _trendyolMappingServices.GetAttributeMappingById(mappingId);

            if (existingMapping == null)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status204NoContent,
                    Value = "Eşleştirme bulunamadı."
                };
            }

            try
            {
                _trendyolMappingServices.RemoveAttributePairing(existingMapping.Id);
            }
            catch (Exception)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme kaldırılırken hata oluştur. Sayfayı yenileyip tekrar deneyin"
                };
            }

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Eşleştirme kaldırıldı"
            };

        }
    }
}
