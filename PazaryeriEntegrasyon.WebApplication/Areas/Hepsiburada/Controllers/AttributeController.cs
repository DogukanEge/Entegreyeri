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
using PazaryeriEntegrasyon.WebApplication.ViewModels;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.Controllers
{
    public class AttributeController : BaseController
    {
        private readonly IProductService _productService;
        private readonly IConfigurationService<HepsiburadaConfiguration> _configService;
        private readonly IHepsiburadaMappingService _hepsiburadaMappingService;
        private readonly IMemoryCacheManager _memoryCacheManager;
        private readonly IHepsiburadaCategoryService _hepsiburadaCategoryService;
        private readonly IPublishedProductService _publishedProductService;

        public AttributeController(IProductService productService,
                                 IConfigurationService<HepsiburadaConfiguration> configService,
                                 IHepsiburadaMappingService hepsiburadaMappingService,
                                 IMemoryCacheManager memoryCacheManager,
                                 IHepsiburadaCategoryService hepsiburadaCategoryService,
                                 IPublishedProductService publishedProductService)
        {
            _productService = productService;
            _configService = configService;
            _hepsiburadaMappingService = hepsiburadaMappingService;
            _memoryCacheManager = memoryCacheManager;
            _hepsiburadaCategoryService = hepsiburadaCategoryService;
            _publishedProductService = publishedProductService;
        }


        public IActionResult Pairings(int? pageNumber = 1, int? pageSize = 25, string hideOutOfStock = "off",
                                      int? brandSelect = null, int? categorySelect = null,
                                      string barcode = null, string sku = null, string showAll = "off")
        {
            ViewBag.HideOutOfStock = hideOutOfStock;
            ViewBag.ShowAll = showAll;

            IQueryable<ProductVariant> products;

            if (showAll == "on")
            {
                products = _productService.GetAllProductVariantsNoTracking();
            }
            else
            {
                products = _publishedProductService.GetNonPublishedVariantForMarketplaceksAsIQueryable(Data.Constants.Marketplace.Hepsiburada);
            }

            pageSize = pageSize < 0 ? 1 : pageSize;
            pageNumber = pageNumber < 0 ? 1 : pageNumber;

            products = products.Include(o => o.ParentProduct).ThenInclude(o => o.Category).Include(o => o.ProductPictures);

            var config = _configService.GetConfigration();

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
            var mappedCategories = _hepsiburadaMappingService.GetAllCategoryMappingsAsIQuerable().ToList();

            //sadece kategori eşleştirmesi yapılmış kategorilere ait ürünlerin filtrelenmesi
            products = products.Where(o => mappedCategories.Select(map => map.CategoryId).Contains(o.ParentProduct.CategoryId));

            if (hideOutOfStock == "on")
                products = products.Where(o => o.StockQuantity > 0);

            var orderedVariants = products.OrderBy(o => o.ParentProductId).Include(o => o.ParentProduct).ThenInclude(o => o.ProductBasedCategoryMappings);

            int totalCount = products.Count();

            var variants = orderedVariants.Skip(Convert.ToInt32((pageNumber - 1)) * Convert.ToInt32(pageSize)).Take(Convert.ToInt32(pageSize));

            variants = variants.Include(o => o.HepsiburadaAttributeMapings);


            var variantsList = variants.ToList();

            List<HepsiburadaAttributePairingsVM> hepsiburadaAttributeVm = new List<HepsiburadaAttributePairingsVM>();

            foreach (var variant in variantsList)
            {
                var productBasedCategory = variant.ParentProduct.ProductBasedCategoryMappings.Where(o => o.Marketplace == (int)Marketplace.Hepsiburada).SingleOrDefault();

                if(productBasedCategory != null)
                {
                    HepsiburadaAttributePairingsVM attributesVM = new HepsiburadaAttributePairingsVM();
                    attributesVM.ProductVariant = variant;

                    attributesVM.HepsiburadaCategoryMapping = new HepsiburadaCategoryMapping()
                    {
                        HBCategoryId = productBasedCategory.MarketplaceCategoryId,
                        HBCategoryName = productBasedCategory.MarketplaceCategoryName + "*",
                        Category = new Category()
                        {
                            KorgunKod = "UBAZLI",
                            Name = $"ÜB-{productBasedCategory.MarketplaceCategoryName}"
                        }
                    };

                    var categoryAttributes = new CategoryAttributes();

                    var attributesInCache = _memoryCacheManager.Get<CategoryAttributes>($"HBCategoryAttributes-{productBasedCategory.MarketplaceCategoryId}");

                    if (attributesInCache == null)
                    {
                        try
                        {
                            var hbCategoryAttributes = _hepsiburadaCategoryService.GetCategoryAttributes(productBasedCategory.MarketplaceCategoryId);

                            if (!hbCategoryAttributes.Success)
                                return ErrorPage($"Hepsiburadadan kategoriye ait özellikler alınırken hata oluştu. \n Hata Kodu: {hbCategoryAttributes.Code}\n Hata Mesajı: {hbCategoryAttributes.Message}\n" +
                                    $"Hatalı kategori: {productBasedCategory.MarketplaceCategoryName}.");

                            _memoryCacheManager.Set(hbCategoryAttributes, $"HBCategoryAttributes-{productBasedCategory.MarketplaceCategoryId}", 60 * 24);
                            categoryAttributes = hbCategoryAttributes;
                        }
                        catch (ApiException ex)
                        {
                            return ErrorPage($"Hepsiburadadan kategoriye ait özellikler çekilemedi.\n {ex.Message}");
                        }
                    }
                    else
                        categoryAttributes = attributesInCache;

                    attributesVM.CategoryAttributes = categoryAttributes.Data;

                    foreach (var attribute in categoryAttributes.Data.Attributes)
                    {
                        var attributeValues = new CategoryAttributeValues();

                        if (attribute.Type == "enum")
                        {
                            var attributeInCache = _memoryCacheManager.Get<CategoryAttributeValues>($"HBCategoryAttributeValuesCategoryID-{productBasedCategory.MarketplaceCategoryId}AttributeID-{attribute.Id}");

                            if (attributeInCache == null)
                            {
                                try
                                {
                                    attributeValues = _hepsiburadaCategoryService.GetAttributeValues(productBasedCategory.MarketplaceCategoryId, attribute.Id);
                                }
                                catch (ApiException ex)
                                {
                                    return ErrorPage($"Hepsiburadadan özelliğe ait bilgiler alınamadı. \n Hata Kodu: {ex.ErrorCode} \n Hata İçeriği: {ex.ErrorContent}");
                                }

                                _memoryCacheManager.Set(attributeValues, $"HBCategoryAttributeValuesCategoryID-{productBasedCategory.MarketplaceCategoryId}AttributeID-{attribute.Id}", 60 * 24);
                            }
                            else
                                attributeValues = attributeInCache;
                        }

                        attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                        {
                            AttributeName = attribute.Name,
                            AttributeValues = attributeValues.AttributeValues.ToList(),
                            CustomValue = attribute.Type == "string",
                            AttributeId = attribute.Id,
                            Mandatory = attribute.Mandatory,
                            MultiValue = false
                        });
                    }

                    attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                    {
                        AttributeName = "Kargo Süresi",
                        AttributeValues = new List<CategoryAttributeValueDTO>(),
                        CustomValue = true,
                        AttributeId = "EY_CUST_dispatch_time",
                        Mandatory = !config.EnableDefautlShipmentPeriod,
                        MultiValue = false
                    });


                    attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                    {
                        AttributeName = "Garanti Süresi(Ay)",
                        AttributeValues = new List<CategoryAttributeValueDTO>(),
                        CustomValue = true,
                        AttributeId = "EY_CUST_warranty_period",
                        Mandatory = !config.EnableDefaultWarrantyPeriod,
                        MultiValue = false
                    });

                    attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                    {
                        AttributeName = "Ürün Açıklaması",
                        AttributeValues = new List<CategoryAttributeValueDTO>(),
                        CustomValue = true,
                        AttributeId = "EY_CUST_description",
                        Mandatory = false,
                        MultiValue = false
                    });


                    if (config.EnableCustomKgDs)
                    {
                        attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                        {
                            AttributeName = "KG/Desi",
                            AttributeValues = new List<CategoryAttributeValueDTO>(),
                            CustomValue = true,
                            AttributeId = "EY_CUST_kg_desi",
                            Mandatory = true,
                            MultiValue = false
                        });
                    }

                    //daha önce yapılan eşleştirmelerin veritabanından çıkarılması.
                    foreach (var mappedVariant in variantsList.Where(o => o.HepsiburadaAttributeMapings.Count != 0))
                    {
                        var existingMappingsIds = variant.HepsiburadaAttributeMapings.Select(o => o.HBAttributeId).ToList();

                        var attributeValues = attributesVM.AttributeValues.Where(o => existingMappingsIds.Contains(o.AttributeId)).ToList();

                        foreach (var attributes in attributeValues)
                        {
                            if (!attributes.MultiValue)
                            {
                                attributesVM.AttributeValues.Remove(attributes);
                            }
                        }
                    }

                    foreach (var variantAttribute in categoryAttributes.Data.VariantAttributes)
                    {
                        var variantAttributeValues = new CategoryAttributeValues();

                        if (variantAttribute.Type == "enum")
                        {
                            var variantAttributeValuesInCache = _memoryCacheManager.Get<CategoryAttributeValues>($"HBCategoryAttributeValuesCategoryID-{productBasedCategory.MarketplaceCategoryId}AttributeID-{variantAttribute.Id}");

                            if (variantAttributeValuesInCache == null)
                            {
                                try
                                {
                                    variantAttributeValues = _hepsiburadaCategoryService.GetAttributeValues(productBasedCategory.MarketplaceCategoryId, variantAttribute.Id);
                                }
                                catch (ApiException ex)
                                {
                                    return ErrorPage($"Hepsiburadadan varyant özelliğine ait bilgiler alınırken hata oluştu. \n Hata Kodu: {ex.ErrorCode} \n Hata Mesajı: {ex.ErrorContent}");
                                }
                            }
                            else
                                variantAttributeValues = variantAttributeValuesInCache;

                            _memoryCacheManager.Set(variantAttributeValues, $"HBCategoryAttributeValuesCategoryID-{productBasedCategory.MarketplaceCategoryId}AttributeID-{variantAttribute.Id}", 60 * 24);
                        }

                        attributesVM.VariantAttributeValues.Add(new HBAttributeValuesWithName()
                        {
                            AttributeName = variantAttribute.Name,
                            AttributeValues = variantAttributeValues.AttributeValues.ToList(),
                            CustomValue = variantAttribute.Type == "string",
                            AttributeId = variantAttribute.Id,
                            Mandatory = variantAttribute.Mandatory,
                            MultiValue = variantAttribute.MultiValue
                        });
                    }


                    foreach (var mappedVariant in variantsList.Where(o => o.HepsiburadaAttributeMapings.Count != 0))
                    {
                        var existingMappingsIds = variant.HepsiburadaAttributeMapings.Select(o => o.HBAttributeId).ToList();

                        var attributeValues = attributesVM.VariantAttributeValues.Where(o => existingMappingsIds.Contains(o.AttributeId)).ToList();

                        foreach (var attributes in attributeValues)
                        {
                            attributesVM.VariantAttributeValues.Remove(attributes);
                        }
                    }

                    hepsiburadaAttributeVm.Add(attributesVM);
                }
                else
                {
                    HepsiburadaAttributePairingsVM attributesVM = new HepsiburadaAttributePairingsVM();
                    attributesVM.ProductVariant = variant;

                    var productHBCategoryMapping = _hepsiburadaMappingService.GetCategoryMappingForProduct(variant.ParentProductId);
                    attributesVM.HepsiburadaCategoryMapping = productHBCategoryMapping;

                    if (productHBCategoryMapping == null)
                        continue;

                    var categoryAttributes = new CategoryAttributes();

                    var attributesInCache = _memoryCacheManager.Get<CategoryAttributes>($"HBCategoryAttributes-{productHBCategoryMapping.HBCategoryId}");

                    if (attributesInCache == null)
                    {
                        try
                        {
                            var hbCategoryAttributes = _hepsiburadaCategoryService.GetCategoryAttributes(productHBCategoryMapping.HBCategoryId);

                            if (!hbCategoryAttributes.Success)
                                return ErrorPage($"Hepsiburadadan kategoriye ait özellikler alınırken hata oluştu. \n Hata Kodu: {hbCategoryAttributes.Code}\n Hata Mesajı: {hbCategoryAttributes.Message}\n" +
                                    $"Hatalı kategori: {productHBCategoryMapping.HBCategoryName}.");

                            _memoryCacheManager.Set(hbCategoryAttributes, $"HBCategoryAttributes-{productHBCategoryMapping.HBCategoryId}", 60 * 24);
                            categoryAttributes = hbCategoryAttributes;
                        }
                        catch (ApiException ex)
                        {
                            return ErrorPage($"Hepsiburadadan kategoriye ait özellikler çekilemedi.\n {ex.Message}");
                        }
                    }
                    else
                        categoryAttributes = attributesInCache;

                    attributesVM.CategoryAttributes = categoryAttributes.Data;

                    foreach (var attribute in categoryAttributes.Data.Attributes)
                    {
                        var attributeValues = new CategoryAttributeValues();

                        if (attribute.Type == "enum")
                        {
                            var attributeInCache = _memoryCacheManager.Get<CategoryAttributeValues>($"HBCategoryAttributeValuesCategoryID-{productHBCategoryMapping.HBCategoryId}AttributeID-{attribute.Id}");

                            if (attributeInCache == null)
                            {
                                try
                                {
                                    attributeValues = _hepsiburadaCategoryService.GetAttributeValues(productHBCategoryMapping.HBCategoryId, attribute.Id);
                                }
                                catch (ApiException ex)
                                {
                                    return ErrorPage($"Hepsiburadadan özelliğe ait bilgiler alınamadı. \n Hata Kodu: {ex.ErrorCode} \n Hata İçeriği: {ex.ErrorContent}");
                                }

                                _memoryCacheManager.Set(attributeValues, $"HBCategoryAttributeValuesCategoryID-{productHBCategoryMapping.HBCategoryId}AttributeID-{attribute.Id}", 60 * 24);
                            }
                            else
                                attributeValues = attributeInCache;
                        }

                        attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                        {
                            AttributeName = attribute.Name,
                            AttributeValues = attributeValues.AttributeValues.ToList(),
                            CustomValue = attribute.Type == "string",
                            AttributeId = attribute.Id,
                            Mandatory = attribute.Mandatory,
                            MultiValue = false
                        });
                    }

                    attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                    {
                        AttributeName = "Kargo Süresi",
                        AttributeValues = new List<CategoryAttributeValueDTO>(),
                        CustomValue = true,
                        AttributeId = "EY_CUST_dispatch_time",
                        Mandatory = !config.EnableDefautlShipmentPeriod,
                        MultiValue = false
                    });


                    attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                    {
                        AttributeName = "Garanti Süresi(Ay)",
                        AttributeValues = new List<CategoryAttributeValueDTO>(),
                        CustomValue = true,
                        AttributeId = "EY_CUST_warranty_period",
                        Mandatory = !config.EnableDefaultWarrantyPeriod,
                        MultiValue = false
                    });

                    attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                    {
                        AttributeName = "Ürün Açıklaması",
                        AttributeValues = new List<CategoryAttributeValueDTO>(),
                        CustomValue = true,
                        AttributeId = "EY_CUST_description",
                        Mandatory = false,
                        MultiValue = false
                    });


                    if (config.EnableCustomKgDs)
                    {
                        attributesVM.AttributeValues.Add(new HBAttributeValuesWithName()
                        {
                            AttributeName = "KG/Desi",
                            AttributeValues = new List<CategoryAttributeValueDTO>(),
                            CustomValue = true,
                            AttributeId = "EY_CUST_kg_desi",
                            Mandatory = true,
                            MultiValue = false
                        });
                    }

                    //daha önce yapılan eşleştirmelerin veritabanından çıkarılması.
                    foreach (var mappedVariant in variantsList.Where(o => o.HepsiburadaAttributeMapings.Count != 0))
                    {
                        var existingMappingsIds = variant.HepsiburadaAttributeMapings.Select(o => o.HBAttributeId).ToList();

                        var attributeValues = attributesVM.AttributeValues.Where(o => existingMappingsIds.Contains(o.AttributeId)).ToList();

                        foreach (var attributes in attributeValues)
                        {
                            if (!attributes.MultiValue)
                            {
                                attributesVM.AttributeValues.Remove(attributes);
                            }
                        }
                    }

                    foreach (var variantAttribute in categoryAttributes.Data.VariantAttributes)
                    {
                        var variantAttributeValues = new CategoryAttributeValues();

                        if (variantAttribute.Type == "enum")
                        {
                            var variantAttributeValuesInCache = _memoryCacheManager.Get<CategoryAttributeValues>($"HBCategoryAttributeValuesCategoryID-{productHBCategoryMapping.HBCategoryId}AttributeID-{variantAttribute.Id}");

                            if (variantAttributeValuesInCache == null)
                            {
                                try
                                {
                                    variantAttributeValues = _hepsiburadaCategoryService.GetAttributeValues(productHBCategoryMapping.HBCategoryId, variantAttribute.Id);
                                }
                                catch (ApiException ex)
                                {
                                    return ErrorPage($"Hepsiburadadan varyant özelliğine ait bilgiler alınırken hata oluştu. \n Hata Kodu: {ex.ErrorCode} \n Hata Mesajı: {ex.ErrorContent}");
                                }
                            }
                            else
                                variantAttributeValues = variantAttributeValuesInCache;

                            _memoryCacheManager.Set(variantAttributeValues, $"HBCategoryAttributeValuesCategoryID-{productHBCategoryMapping.HBCategoryId}AttributeID-{variantAttribute.Id}", 60 * 24);
                        }

                        attributesVM.VariantAttributeValues.Add(new HBAttributeValuesWithName()
                        {
                            AttributeName = variantAttribute.Name,
                            AttributeValues = variantAttributeValues.AttributeValues.ToList(),
                            CustomValue = variantAttribute.Type == "string",
                            AttributeId = variantAttribute.Id,
                            Mandatory = variantAttribute.Mandatory,
                            MultiValue = variantAttribute.MultiValue
                        });
                    }


                    foreach (var mappedVariant in variantsList.Where(o => o.HepsiburadaAttributeMapings.Count != 0))
                    {
                        var existingMappingsIds = variant.HepsiburadaAttributeMapings.Select(o => o.HBAttributeId).ToList();

                        var attributeValues = attributesVM.VariantAttributeValues.Where(o => existingMappingsIds.Contains(o.AttributeId)).ToList();

                        foreach (var attributes in attributeValues)
                        {
                            attributesVM.VariantAttributeValues.Remove(attributes);
                        }
                    }
                
                    hepsiburadaAttributeVm.Add(attributesVM);
                }
            }

            return View(new StaticPagedList<HepsiburadaAttributePairingsVM>(hepsiburadaAttributeVm, (int)pageNumber, (int)pageSize, totalCount));


        }

        [HttpPost]
        public JsonResult SavePairings([FromBody] List<HBAttributeMappingDTO> mappingDTOs)
        {
            HBAttributePairingResult hBAttributePairingResult = new HBAttributePairingResult();

            List<string> errorMsgHTML = new List<string>();
            errorMsgHTML.Add("<ul>");
            foreach (var mapping in mappingDTOs)
            {
                //multivalue olmayan değerler kontrol ediliyor
                if (!mapping.MultiValue)
                {
                    var existingMapping = _hepsiburadaMappingService.GetMappingForAttribute(mapping.ProductVariantId, mapping.HBAttributeId);
                    //multivalue olmayan özelliğe birden fazla değer eklenmez
                    if (existingMapping.Count() > 0)
                    {
                        errorMsgHTML.Add($"<li>{mapping.ProductBarcode} barkodlu ürünün {mapping.HBAttributeName} özelliği zaten mevcut.</li>");
                        continue;
                    }

                    var hepsiburadaAttributeMapping = new HepsiburadaAttributeMapping
                    {
                        HBAttributeId = mapping.HBAttributeId,
                        CustomValue = mapping.CustomValue,
                        HBAttributeName = mapping.HBAttributeName,
                        HBAttributeValueName = mapping.HBAttributeValueName,
                        ProductVariantId = mapping.ProductVariantId
                    };

                    _hepsiburadaMappingService.InsertAttributeMapping(hepsiburadaAttributeMapping);
                    hBAttributePairingResult.VariantRowGuid.Add(mapping.PairID);
                }
                //multivalue değer birden fazla değer alabilir. Eşleştirme yapılır
                else
                {
                    var existingMapping = _hepsiburadaMappingService.GetMappingForAttribute(mapping.ProductVariantId, mapping.HBAttributeId);

                    if (existingMapping.Where(o => o.HBAttributeValueName == mapping.HBAttributeValueName && o.ProductVariantId == mapping.ProductVariantId && o.HBAttributeId == mapping.HBAttributeId).Count() > 0)
                    {
                        errorMsgHTML.Add($"<li>{mapping.ProductBarcode} barkodlu ürünün {mapping.HBAttributeName} özelliğinde {mapping.HBAttributeValueName} zaten mevcut.</li>");
                        continue;
                    }

                    var hepsiburadaAttributeMapping = new HepsiburadaAttributeMapping
                    {
                        HBAttributeId = mapping.HBAttributeId,
                        CustomValue = mapping.CustomValue,
                        HBAttributeName = mapping.HBAttributeName,
                        HBAttributeValueName = mapping.HBAttributeValueName,
                        ProductVariantId = mapping.ProductVariantId
                    };

                    _hepsiburadaMappingService.InsertAttributeMapping(hepsiburadaAttributeMapping);
                    hBAttributePairingResult.VariantRowGuid.Add(mapping.PairID);
                }

            }

            errorMsgHTML.Add("</ul>");

            hBAttributePairingResult.PairedWithoutErrors = hBAttributePairingResult.VariantRowGuid.Count == mappingDTOs.Count;
            hBAttributePairingResult.ResultHTML = hBAttributePairingResult.PairedWithoutErrors ? "Başarılı" : string.Join("", errorMsgHTML);

            hBAttributePairingResult.VariantRowGuid = hBAttributePairingResult.VariantRowGuid.Distinct().ToList();
            return new JsonResult(new { })
            {
                StatusCode = hBAttributePairingResult.PairedWithoutErrors ? StatusCodes.Status201Created : StatusCodes.Status207MultiStatus,
                Value = hBAttributePairingResult
            };
        }

        public IActionResult Paired(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _productService.GetAllProductsAsIQueryable().Include(o => o.ProductVariants).ThenInclude(y => y.HepsiburadaAttributeMapings).Where(o => o.ProductVariants.Any(v => v.HepsiburadaAttributeMapings.Count > 0));

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Name.Contains(search) || o.SKU == search);
            }

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));

        }

        public JsonResult RemovePairing(int mappingId)
        {
            var existingMapping = _hepsiburadaMappingService.GetAttributeMappingById(mappingId);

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
                _hepsiburadaMappingService.RemoveAttributeMapping(existingMapping);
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
