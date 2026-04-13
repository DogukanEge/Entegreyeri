using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.DTO;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using PazaryeriEntegrasyon.WebApplication.Services.Messages;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.ViewModels;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Controllers
{
    public class MarketplaceController : BaseController
    {
        private readonly IPriceAdjustmentService _priceAdjustmentService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IActiveMarketplaceService _activeMarketplaceService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IProductBasedCategoryMappingService _productBasedCategoryMappingService;
        private readonly ITrendyolMappingServices _trendyolMappingService;
        private readonly IBrandPriceAdjustmentService _brandPriceAdjustmentService;
        private readonly IBrandService _brandService;
        private readonly IHepsiburadaMappingService _hepsiburadaMappingService;
        private readonly ICategoryService _categoryService;
        private readonly IPassiveProductService _passiveProductService;
        private readonly INotificationService _notificationService;

        public MarketplaceController(IPriceAdjustmentService priceAdjustmentService,
                                    IOrderService orderService,
                                    IProductService productService,
                                    IUpdateQueueService updateQeueueService,
                                    IActiveMarketplaceService activeMarketplaceService,
                                    IPublishedProductService publishedProductService,
                                    IProductBasedCategoryMappingService productBasedCategoryMappingService,
                                    ITrendyolMappingServices trendyolMappingService,
                                    IBrandPriceAdjustmentService brandPriceAdjustmentService,
                                    IBrandService brandService,
                                    IHepsiburadaMappingService hepsiburadaMappingService,
                                    IPassiveProductService passiveProductService,
                                    ICategoryService categoryService,
                                    INotificationService notificationService)
        {
            _priceAdjustmentService = priceAdjustmentService;
            _orderService = orderService;
            _productService = productService;
            _updateQueueService = updateQeueueService;
            _activeMarketplaceService = activeMarketplaceService;
            _publishedProductService = publishedProductService;
            _productBasedCategoryMappingService = productBasedCategoryMappingService;
            _trendyolMappingService = trendyolMappingService;
            _brandPriceAdjustmentService = brandPriceAdjustmentService;
            _brandService = brandService;
            _hepsiburadaMappingService = hepsiburadaMappingService;
            _passiveProductService = passiveProductService;
            _categoryService = categoryService;
            _notificationService = notificationService;
        }


        #region PriceAdjust


        [HttpGet]
        public JsonResult RemoveCategoryPriceAdjust(int categoryId, int marketplace)
        {
            var existingAdjustmentForCategory = _priceAdjustmentService.GetPriceAdjustmentForCategoryId(categoryId, (Marketplace)marketplace);

            if (existingAdjustmentForCategory == null)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Mevcut eşleştirme bulunamadı."
                });
            }

            var hepsiburadaActive = _activeMarketplaceService.HepsiburadaActive();
            var trendyolActive = _activeMarketplaceService.TrendyolActive();
            List<UpdateQueue> updateQueues = new List<UpdateQueue>();

            if (marketplace == (int)Marketplace.Hepsiburada)
            {
                if (!hepsiburadaActive)
                {
                    return new JsonResult(new
                    {
                        StatusCode = 400,
                        Value = "Aktif olmayan pazaryerinde işlem gerçekleştirilemez."
                    });
                }

                var onSaleProducts = _publishedProductService.GetPublishedProductForMarketplaceAndStatus(Marketplace.Hepsiburada, PublishedProductStatus.ON_SALE)
                    .Where(o => o.ProductVariant.ParentProduct.CategoryId == categoryId)
                    .Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                    .ToList();

                foreach (var product in onSaleProducts)
                {
                    if (!_updateQueueService.ExistsInQueue((Marketplace)marketplace, product.ProductVariantId))
                    {
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = marketplace,
                            ProductId = product.ProductVariant.ParentProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                    }
                }
            }
            else
            {
                if (!trendyolActive)
                {
                    return new JsonResult(new
                    {
                        StatusCode = 400,
                        Value = "Aktif olmayan pazaryerinde işlem gerçekleştirilemez."
                    });
                }

                var publishedProducts = _publishedProductService.GetPublishedProductForMarketplaceAndCategory((Marketplace)marketplace, categoryId);

                foreach (var product in publishedProducts)
                {
                    if (!_updateQueueService.ExistsInQueue((Marketplace)marketplace, product.ProductVariantId))
                    {
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = marketplace,
                            ProductId = product.ProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                    }
                }
            }

            _updateQueueService.Insert(updateQueues);
            _priceAdjustmentService.DeleteCategoryPriceAdjustment(existingAdjustmentForCategory);

            return new JsonResult(new
            {
                StatusCode = 200,
                Value = "Kategoriye ait fiyat düzenlemesi kaldırıldı."
            });
        }

        public IActionResult Brands()
        {
            var brands = _brandService.GetAllBrandsAsIQueryable();

            return View(brands);
        }


        [HttpPost]
        public JsonResult SaveBrandPriceAdjustment([FromBody] List<BrandPriceAdjustmentDTO> brandPriceAdjustmentDTOs)
        {
            var newAdjustments = new List<BrandPriceAdjustment>();

            foreach (var dto in brandPriceAdjustmentDTOs)
            {
                if (dto.AdjustmentPercentage <= 0 || dto.AdjustmentPercentage >= 100)
                    continue;


                foreach(var marketplace in dto.Marketplaces)
                {
                    var existingAdjustment = _brandPriceAdjustmentService.GetBrandPriceAdjustment(marketplace, dto.BrandId);

                    if(existingAdjustment == null)
                    {
                        newAdjustments.Add(new BrandPriceAdjustment()
                        {
                            AdjustmentPercentage = dto.AdjustmentPercentage,
                            Marketplace = marketplace,
                            BrandId = dto.BrandId,
                            PriceAdjustmentType = dto.PriceAdjustmentType
                        });
                    }
                    else 
                    {
                        existingAdjustment.AdjustmentPercentage = dto.AdjustmentPercentage;
                        existingAdjustment.PriceAdjustmentType = dto.PriceAdjustmentType;
                        _brandPriceAdjustmentService.Update(existingAdjustment);
                    }


                }
                
            }

            //yeni gelenler ve güncellenenler için güncelleme kuyruğu işlemlerini yap


            _brandPriceAdjustmentService.Insert(newAdjustments);

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Fiyat düzenlemeleri eklendi"
            };
        }

        [HttpPost]
        public JsonResult SaveCategoryPriceAdjust([FromBody] List<CategoryPriceAdjustDTO> categoryPriceAdjustDTO, int marketplace)
        {
            var hepsiburadaActive = _activeMarketplaceService.HepsiburadaActive();
            var trendyolActive = _activeMarketplaceService.TrendyolActive();
            List<UpdateQueue> updateQueues = new List<UpdateQueue>();

            foreach (var priceAdjustment in categoryPriceAdjustDTO)
            {
                if (priceAdjustment.AdjustPercentage <= 0 && priceAdjustment.AdjustPercentage >= 100)
                    continue;

                 var existingMapping = _priceAdjustmentService.GetPriceAdjustmentForCategoryId(priceAdjustment.CategoryId, (Data.Constants.Marketplace)marketplace);

                if (existingMapping?.AdjustPercentage == priceAdjustment.AdjustPercentage)
                    continue;

                //hepsiburada satışta olan ürünler onsaleproduct sayfasında mevcut
                if (marketplace == (int)Marketplace.Hepsiburada)
                {
                    if (!hepsiburadaActive)
                        continue;

                    var onSaleProducts = _publishedProductService.GetPublishedProductForMarketplaceAndStatus(Marketplace.Hepsiburada, PublishedProductStatus.ON_SALE)
                        .Where(o => o.ProductVariant.ParentProduct.CategoryId == priceAdjustment.CategoryId)
                        .Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                        .ToList();

                    foreach (var product in onSaleProducts)
                    {
                        if (!_updateQueueService.ExistsInQueue((Marketplace)marketplace, product.ProductVariantId))
                        {
                            updateQueues.Add(new UpdateQueue()
                            {
                                Marketplace = marketplace,
                                ProductId = product.ProductVariant.ParentProductId,
                                ProductVariantId = product.ProductVariantId
                            });
                        }
                    }

                    if (existingMapping != null)
                    {
                        existingMapping.AdjustPercentage = priceAdjustment.AdjustPercentage;
                        _priceAdjustmentService.UpdateCategoryPriceAdjustment(existingMapping);
                    }
                    else
                    {
                        _priceAdjustmentService.InsertCategoryPriceAdjustment(new CategoryPriceAdjustment()
                        {
                            AdjustPercentage = priceAdjustment.AdjustPercentage,
                            CategoryId = priceAdjustment.CategoryId,
                            Marketplace = marketplace
                        });
                    }
                }
                //diğer pazaryerleri(trendyol) publishedproducts kısmında bulunuyor
                else
                {
                    if (!trendyolActive)
                        continue;

                    var publishedProducts = _publishedProductService.GetPublishedProductForMarketplaceAndCategory((Marketplace)marketplace, priceAdjustment.CategoryId);

                    foreach (var product in publishedProducts)
                    {
                        if (!_updateQueueService.ExistsInQueue((Marketplace)marketplace, product.ProductVariantId))
                        {
                            updateQueues.Add(new UpdateQueue()
                            {
                                Marketplace = marketplace,
                                ProductId = product.ProductId,
                                ProductVariantId = product.ProductVariantId
                            });
                        }
                    }

                    if (existingMapping != null)
                    {
                        existingMapping.AdjustPercentage = priceAdjustment.AdjustPercentage;
                        _priceAdjustmentService.UpdateCategoryPriceAdjustment(existingMapping);                        
                    }
                    else
                    {
                        _priceAdjustmentService.InsertCategoryPriceAdjustment(new CategoryPriceAdjustment()
                        {
                            AdjustPercentage = priceAdjustment.AdjustPercentage,
                            CategoryId = priceAdjustment.CategoryId,
                            Marketplace = marketplace
                        });
                    }
                }
            }

            _updateQueueService.Insert(updateQueues);
            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Fiyat düzenlemeleri eklendi"
            };
        }


        public IActionResult GetPriceAdjustmentForProduct(int productVariantId, int marketplace)
        {
            var existingPriceAdjust = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplace(productVariantId, (Marketplace)marketplace);

            return PartialView("_ProductPriceAdjust", existingPriceAdjust ?? new MarketplaceProductPrice() { ProductVariantId = productVariantId, Marketplace = marketplace });
        }

        public JsonResult SavePriceAdjustForProduct([FromBody] MarketplaceProcutPriceDTO marketplaceProductPrice)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Eşleştirme geçerli değil"
                });
            }

            if (marketplaceProductPrice == null)
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Fiyat eşleştirmesi boş"
                });

            if(marketplaceProductPrice.SalePrice != null && marketplaceProductPrice.ListPrice != null)
            {
                if(marketplaceProductPrice.SalePrice > marketplaceProductPrice.ListPrice)
                {
                    return new JsonResult(new
                    {
                        StatusCode = 400,
                        Value = "Liste fiyatı satış fiyatından büyük olamaz."
                    });
                }
            }

            if(marketplaceProductPrice.SalePrice == null && marketplaceProductPrice.ListPrice == null && (marketplaceProductPrice.AdjustmentPercentage == null || marketplaceProductPrice?.AdjustmentPercentage == 0))
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Eşleştirme geçerli değil"
                });
            }

            var msg = "";

            //yüzdelik var
            if (marketplaceProductPrice?.AdjustmentPercentage > 0)
            {
                marketplaceProductPrice.ListPrice = null;
                marketplaceProductPrice.SalePrice = null;
                msg = $"{marketplaceProductPrice.AdjustmentPercentage} yüzdelik artış eklendi.";
            }
            //yüzdelik yok hem satış hem liste fiyatı var
            else if((marketplaceProductPrice.SalePrice != null || marketplaceProductPrice.SalePrice > 0 ) && (marketplaceProductPrice.ListPrice != null || marketplaceProductPrice.ListPrice > 0))
            {
                msg += $"Kaydedilen liste fiyatı: {marketplaceProductPrice.ListPrice}\nKaydedilen satış fiyatı: {marketplaceProductPrice.SalePrice}";
            }
            //yüzdelik yok liste fiyatı yok sadece satış fiyatı var
            else if (marketplaceProductPrice.SalePrice != null || marketplaceProductPrice.SalePrice > 0)
            {
                msg = $"Kaydedilen satış fiyatı: {marketplaceProductPrice.SalePrice}";
            }
            else
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Eşleştirme geçerli değil"
                });
            }

            var variantEntity = _productService.GetAllProductVariantsNoTracking().Where(o => o.Id == marketplaceProductPrice.ProductVariantId).Single();

            if (marketplaceProductPrice.SameAdjustmentForVariants)
            {
                var productVariants = _productService.GetAllProductsAsIQueryable().Where(o => o.Id == variantEntity.ParentProductId).Select(o => o.ProductVariants).First();

                var newAdjustments = new List<MarketplaceProductPrice>();
                var updatedAdjustments = new List<MarketplaceProductPrice>();
                foreach(var variant in productVariants)
                {
                    var existingAdjustForVariant = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplace(variant.Id, (Marketplace)marketplaceProductPrice.Marketplace);

                    if(existingAdjustForVariant == null)
                    {
                        newAdjustments.Add(new MarketplaceProductPrice()
                        {
                            Marketplace = marketplaceProductPrice.Marketplace,
                            AdjustmentPercentage = marketplaceProductPrice.AdjustmentPercentage,
                            SalePrice = marketplaceProductPrice.SalePrice,
                            ListPrice = marketplaceProductPrice.ListPrice,
                            ProductVariantId = variant.Id
                        });
                    }
                    else
                    {
                        existingAdjustForVariant.AdjustmentPercentage = marketplaceProductPrice.AdjustmentPercentage;
                        existingAdjustForVariant.SalePrice = marketplaceProductPrice.SalePrice;
                        existingAdjustForVariant.ListPrice = marketplaceProductPrice.ListPrice;
                        updatedAdjustments.Add(existingAdjustForVariant);
                    }

                    if (_publishedProductService.IsProductVariantPublished((Marketplace)marketplaceProductPrice.Marketplace, variant.Id))
                    {
                        if (!_updateQueueService.ExistsInQueue((Marketplace)marketplaceProductPrice.Marketplace, variant.Id))
                        {
                            _updateQueueService.Insert(new UpdateQueue()
                            {
                                ProductId = variant.ParentProductId,
                                ProductVariantId = variant.Id,
                                Marketplace = (int)marketplaceProductPrice.Marketplace
                            });
                        }
                    }
                }

                if (newAdjustments.Count > 0)
                    _priceAdjustmentService.InsertMarketplaceProductPrice(newAdjustments);

                if(updatedAdjustments.Count > 0)
                    _priceAdjustmentService.UpdateMarketplaceProductPrice(updatedAdjustments);

                return new JsonResult(new
                {
                    StatusCode = 200,
                    Value = "Tüm varyantlar için: " + msg
                });
            }


            var existingAdjust = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplace(marketplaceProductPrice.ProductVariantId, (Marketplace)marketplaceProductPrice.Marketplace);

            if (existingAdjust == null)
            {
                try
                {
                    _priceAdjustmentService.InsertMarketplaceProductPrice(new MarketplaceProductPrice() { 
                        Marketplace = marketplaceProductPrice.Marketplace,
                        AdjustmentPercentage = marketplaceProductPrice.AdjustmentPercentage,
                        SalePrice = marketplaceProductPrice.SalePrice,
                        ListPrice = marketplaceProductPrice.ListPrice,
                        ProductVariantId = marketplaceProductPrice.ProductVariantId
                    });

                    if (_publishedProductService.IsProductVariantPublished((Marketplace)marketplaceProductPrice.Marketplace, marketplaceProductPrice.ProductVariantId))
                    {
                        if (!_updateQueueService.ExistsInQueue((Marketplace)marketplaceProductPrice.Marketplace, marketplaceProductPrice.ProductVariantId))
                        {
                            _updateQueueService.Insert(new UpdateQueue()
                            {
                                ProductId = variantEntity.ParentProductId,
                                ProductVariantId = variantEntity.Id,
                                Marketplace = (int)marketplaceProductPrice.Marketplace
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new JsonResult(new
                    {
                        StatusCode = 500,
                        Value = "Fiyat ayarlaması eklenirken hata oluştu. \n" + ex.Message
                    });
                }

                return new JsonResult(new
                {
                    StatusCode = 200,
                    Value = msg
                });
            }

            existingAdjust.AdjustmentPercentage = marketplaceProductPrice.AdjustmentPercentage;
            existingAdjust.SalePrice = marketplaceProductPrice.SalePrice;
            existingAdjust.ListPrice = marketplaceProductPrice.ListPrice;

            try
            {
                _priceAdjustmentService.UpdateMarketplaceProductPrice(existingAdjust);
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    StatusCode = 500,
                    Value = "Fiyat ayarlaması güncellenirken hata oluştu. \n" + ex.Message
                });
            }

            return new JsonResult(new
            {
                StatusCode = 200,
                Value = msg
            });
        }


        public IActionResult ExistingPriceAdjustments(string search, int? pageNumber = 1, int? pageSize = 25, Marketplace? marketplace = null)
        {
            var data = _priceAdjustmentService.GetAllProductPriceAdjustments();

            if(marketplace != null)
            {
                ViewBag.Marketplace = marketplace;
                data = data.Where(o => o.Marketplace == (int)marketplace);
            }

            if(search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.ProductVariant.Barcode == search);
            }

            data = data.Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                   .OrderBy(o => o.ProductVariant.ParentProduct.SKU);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult RemovePriceAdjustmentForProduct(int mappingId)
        {
            var existingRecord = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplaceById(mappingId);

            if(existingRecord == null)
            {
                return new JsonResult(new
                {
                    StatusCode = 404,
                    Value = "Fiyat eşleştirmesi bulunamadı"
                });
            }

            _priceAdjustmentService.RemoveMarketplaceProductPrice(existingRecord);

            return new JsonResult(new
            {
                StatusCode = 200,
                Value = "Fiyat eşleştirmesi kaldırıldı"
            });
        }

        #endregion

        #region ProductCategoryMapping

        [HttpPost]
        public JsonResult SaveProductBasedCategory([FromBody] List<ProductBasedCategoryDTO> dtos)
        {
            var result = new SaveTrendyolAttributeMappingResultDTO();
            result.PairedWithoutErrors = true;
            List<string> errorMsgHTML = new List<string>();
            errorMsgHTML.Add("<ul>");

            foreach(var mapping in dtos)
            {
                if(_productBasedCategoryMappingService.MappingExistsForMarketplace(mapping.ProductId, (Marketplace)mapping.Marketplace))
                {
                    result.PairedWithoutErrors = false;
                    errorMsgHTML.Add($"<li>{mapping.ProductSKU} SKU'lu ürüne ait kategori eşleştirmesi mevcut.</li>");
                    continue;
                }

                var entity = new ProductBasedCategoryMapping()
                {
                    Marketplace = mapping.Marketplace,
                    MarketplaceCategoryId = mapping.MarketplaceCategoryId,
                    MarketplaceCategoryName = mapping.MarketplaceCategoryName.Trim(),
                    ProductId = mapping.ProductId
                };

                _productBasedCategoryMappingService.Insert(entity);

                if(mapping.Marketplace == (int)Marketplace.Trendyol)
                {
                    _trendyolMappingService.RemoveAttributeMappingsForProduct(mapping.ProductId);
                }
                else if(mapping.Marketplace == (int)Marketplace.Hepsiburada)
                {
                    _hepsiburadaMappingService.RemoveAttributeMappingsForProduct(mapping.ProductId);
                }

                result.VariantRowGuid.Add(mapping.PairGuid);
            }

            result.PairedWithoutErrors = result.VariantRowGuid.Count == dtos.Count;
            result.ResultHTML = result.PairedWithoutErrors ? "Kategori eşleştirmeleri başarılı" : string.Join("", errorMsgHTML);

            result.VariantRowGuid = result.VariantRowGuid.Distinct().ToList();

            errorMsgHTML.Add("</ul>");

            return new JsonResult(new { })
            {
                StatusCode = result.PairedWithoutErrors ? StatusCodes.Status201Created : StatusCodes.Status207MultiStatus,
                Value = result
            };

        }

        [HttpGet]
        public JsonResult RemoveCategoryMapping(int mappingId)
        {
            var existingMapping = _productBasedCategoryMappingService.GetMappingById(mappingId);

            if (existingMapping == null)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme bulunamadı."
                };
            }

            if(existingMapping.Marketplace == (int)Marketplace.Trendyol)
            {
                _trendyolMappingService.RemoveAttributeMappingsForProduct(existingMapping.ProductId);
            }
            else if(existingMapping.Marketplace == (int)Marketplace.Hepsiburada)
            {
                _hepsiburadaMappingService.RemoveAttributeMappingsForProduct(existingMapping.ProductId);
            }

            _productBasedCategoryMappingService.Remove(existingMapping);


            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Eşleştirme kaldırıldı."
            };
        }
        #endregion

        #region Orders
        public IActionResult Orders(string search, int? pageNumber = 1, int? pageSize = 25, int? marketplace = null, DateTime? beginDate = null, DateTime? endDate = null, bool? processedInAccounting = null)
        {
            ViewBag.EndDate = endDate;
            ViewBag.BeginDate = beginDate;
            ViewBag.Marketplace = marketplace;
            ViewBag.Search = search;
            ViewBag.ProcessedInAccounting = processedInAccounting;


            var orders = marketplace != null ? _orderService.GetOrdersForMarketplace((Marketplace)marketplace) : _orderService.GetAllOrdersAsIQueryable().OrderByDescending(o => o.OrderDate);

            orders = orders.Include(o => o.Customer);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                orders = orders.Where(o => o.OrderNumber == search || o.Customer.FullName.Contains(search));
            }

            if (beginDate != null)
                orders = orders.Where(o => o.OrderDate >= beginDate);

            if (endDate != null)
                orders = orders.Where(o => o.OrderDate <= endDate);

            if (processedInAccounting != null)
                orders = orders.Where(o => o.ProcessedInKorgun == processedInAccounting);

            orders = orders.Include(o => o.OrderItems).ThenInclude(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                .Include(o => o.OrderItems).ThenInclude(o => o.ProductVariant).ThenInclude(o => o.ProductPictures);

            return View(orders.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult MarkOrderAsProcessed(int? orderId)
        {
            if (orderId == null)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "OrderId boş. İşlem yapılmayacak!"
                };

            if(_orderService.OrderProcessedInAccountingBySystem((int)orderId))
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Sistem tarafından muhasebeye aktarılan siparişlerin durumu değiştirilemez!"
                };

            try
            {
                _orderService.ChangedAccountingStatusToProcessed((int)orderId);
            }
            catch(Exception ex)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Value = "Sipariş durumu güncellenirken hata oluştu!"
                };
            }

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Sipariş işlendi olarak güncellendi"
            };
        }


        public JsonResult MarkOrderAsUnprocessed(int? orderId)
        {
            if (orderId == null)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "OrderId boş. İşlem yapılmayacak!"
                };

            if (_orderService.OrderProcessedInAccountingBySystem((int)orderId))
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Sistem tarafından muhasebeye aktarılan siparişlerin durumu değiştirilemez!"
                };

            try
            {
                _orderService.ChangeAccountingStatusToUnprocessed((int)orderId);
            }
            catch (Exception ex)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Value = "Sipariş durumu güncellenirken hata oluştu!"
                };
            }

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Sipariş işlenmedi olarak güncellendi."
            };
        }

        #endregion

        #region BlockProducts

        #region Util

        private void AddCategoryToUpdateQueueById(int categoryId, Marketplace marketplace)
        {
            var hepsiburadaActive = _activeMarketplaceService.HepsiburadaActive();
            var trendyolActive = _activeMarketplaceService.TrendyolActive();
            List<UpdateQueue> updateQueues = new List<UpdateQueue>();

            if (marketplace == Marketplace.Hepsiburada)
            {
                if (!hepsiburadaActive)
                {
                    _notificationService.ErrorNotification("Aktif olmayan pazaryerinde işlem gerçekleştirilemez");
                }

                var onSaleProducts = _publishedProductService.GetPublishedProductForMarketplaceAndStatus(Marketplace.Hepsiburada, PublishedProductStatus.ON_SALE)
                    .Where(o => o.ProductVariant.ParentProduct.CategoryId == categoryId)
                    .Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                    .ToList();

                foreach (var product in onSaleProducts)
                {
                    if (!_updateQueueService.ExistsInQueue(marketplace, product.ProductVariantId))
                    {
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = (int)marketplace,
                            ProductId = product.ProductVariant.ParentProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                    }
                }
            }
            else
            {
                if (!trendyolActive)
                {
                    _notificationService.ErrorNotification("Aktif olmayan pazaryerinde işlem gerçekleştirilemez");
                }

                var publishedProducts = _publishedProductService.GetPublishedProductForMarketplaceAndCategory(marketplace, categoryId);

                foreach (var product in publishedProducts)
                {
                    if (!_updateQueueService.ExistsInQueue((Marketplace)marketplace, product.ProductVariantId))
                    {
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = (int)marketplace,
                            ProductId = product.ProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                    }
                }
            }

            _updateQueueService.Insert(updateQueues);
        }

        private void AddBrandToUpdateQueueById(int brandId, Marketplace marketplace)
        {
            var hepsiburadaActive = _activeMarketplaceService.HepsiburadaActive();
            var trendyolActive = _activeMarketplaceService.TrendyolActive();
            List<UpdateQueue> updateQueues = new List<UpdateQueue>();

            if (marketplace == Marketplace.Hepsiburada)
            {
                if (!hepsiburadaActive)
                {
                    _notificationService.ErrorNotification("Aktif olmayan pazaryerinde işlem gerçekleştirilemez");
                }

                var onSaleProducts = _publishedProductService.GetPublishedProductForMarketplaceAndStatus(Marketplace.Hepsiburada, PublishedProductStatus.ON_SALE)
                    .Where(o => o.ProductVariant.ParentProduct.KorgunBrandId == brandId)
                    .Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                    .ToList();

                foreach (var product in onSaleProducts)
                {
                    if (!_updateQueueService.ExistsInQueue(marketplace, product.ProductVariantId))
                    {
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = (int)marketplace,
                            ProductId = product.ProductVariant.ParentProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                    }
                }
            }
            else
            {
                if (!trendyolActive)
                {
                    _notificationService.ErrorNotification("Aktif olmayan pazaryerinde işlem gerçekleştirilemez");
                }

                var publishedProducts = _publishedProductService.GetAll()
                    .Where(o => o.ProductVariant.ParentProduct.KorgunBrandId == brandId)
                    .Where(o => o.Marketplace == (int)Marketplace.Trendyol)
                    .Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                    .ToList();

                foreach (var product in publishedProducts)
                {
                    if (!_updateQueueService.ExistsInQueue(marketplace, product.ProductVariantId))
                    {
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = (int)marketplace,
                            ProductId = product.ProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                    }
                }
            }

            _updateQueueService.Insert(updateQueues);
        }

        private void AddProductToUpdateQueueById(int productId, Marketplace marketplace)
        {
            var variantsForProduct = _productService.GetAllProductVariants().Where(o => o.ParentProductId == productId).ToList();

            foreach(var variant in variantsForProduct)
            {
                if (!_updateQueueService.ExistsInQueue(marketplace, variant.Id))
                {
                    _updateQueueService.Insert(new UpdateQueue()
                    {
                        ProductId = variant.ParentProductId,
                        ProductVariantId = variant.Id,
                        Marketplace = (int)marketplace
                    });
                }
            }

        }
        #endregion
        public IActionResult BlockCategory(string search, int pageNumber = 1, int pageSize = 25)
        {
            var categories = _categoryService.GetCategoriesAsIQueryable();
            var blockedCategoryIds = _passiveProductService.GetAllAsIQueryable().Where(o => o.PassiveType == PassiveEntityType.CATEGORY).Select(o => o.EntityId);
            var nonBlockedCategories = categories.Where(o => !blockedCategoryIds.Contains(o.Id));

            if (!string.IsNullOrWhiteSpace(search))
                nonBlockedCategories = nonBlockedCategories.Where(o => o.Name == search);

            return View(nonBlockedCategories.ToPagedList(pageNumber, pageSize));
        }

        [HttpPost]
        public IActionResult BlockCategoryById(int id)
        {
            var category = _categoryService.GetCategoryById(id);

            if(category == null)
            {
                _notificationService.ErrorNotification("Kategori bulunamadı.");
                return RedirectToAction("BlockCategory");
            }

            _passiveProductService.Insert(new PassiveProduct()
            {
                CreatedAt = DateTime.Now,
                EntityId = category.Id,
                Marketplace = Marketplace.Trendyol,
                PassiveType = PassiveEntityType.CATEGORY
            });

            _notificationService.SuccessNotification("Kategori seçili pazaryeri için pasife alındı.");

            AddCategoryToUpdateQueueById(id, Marketplace.Trendyol);

            return RedirectToAction("BlockCategory");
        }

        [HttpPost]
        public IActionResult UnBlock(int entityId, PassiveEntityType type)
        {
            var entity = _passiveProductService.GetPassiveProduct(entityId, type, Marketplace.Trendyol);

            if(entity == null)
                return ErrorPage("Entity bulunamadı");

            var redirectedAction = "";
            switch (entity.PassiveType)
            {
                case PassiveEntityType.BRAND:
                    redirectedAction = "BlockedBrands";
                    AddBrandToUpdateQueueById(entityId, Marketplace.Trendyol);
                    break;

                case PassiveEntityType.PRODUCT:
                    redirectedAction = "BlockedProducts";
                    AddProductToUpdateQueueById(entityId, Marketplace.Trendyol);
                    break;

                case PassiveEntityType.CATEGORY:
                    redirectedAction = "BlockedCategories";
                    AddCategoryToUpdateQueueById(entityId, Marketplace.Trendyol);
                    break;
            }

            _passiveProductService.Delete(entity);
            _notificationService.SuccessNotification("Pasiflik kaldırıldı.");

            return RedirectToAction(redirectedAction);
        }



        public IActionResult BlockedCategories(string search, int pageNumber =1, int pageSize = 25)
        {
            var blockedCategoryIds = _passiveProductService.GetAllAsIQueryable().Where(o => o.PassiveType == PassiveEntityType.CATEGORY).Select(o => o.EntityId);
            var categories = _categoryService.GetCategoriesAsIQueryable();
            var blockedCategories = categories.Where(o => blockedCategoryIds.Contains(o.Id));
            ViewBag.Search = search;

            if (!string.IsNullOrWhiteSpace(search))
                blockedCategories = blockedCategories.Where(o => o.Name == search);

            return View(blockedCategories.ToPagedList(pageNumber, pageSize));
        }

        public IActionResult BlockBrand(string search, int pageNumber = 1, int pageSize = 25)
        {
            var brands = _brandService.GetAllBrandsAsIQueryable();
            var blockedBrandIds = _passiveProductService.GetAllAsIQueryable().Where(o => o.PassiveType == PassiveEntityType.BRAND).Select(o => o.EntityId);
            var nonBlockedBrands = brands.Where(o => !blockedBrandIds.Contains(o.Id));

            if (!string.IsNullOrWhiteSpace(search))
                nonBlockedBrands = nonBlockedBrands.Where(o => o.Name == search);

            return View(nonBlockedBrands.ToPagedList(pageNumber, pageSize));
        }

        [HttpPost]
        public IActionResult BlockBrandById(int id)
        {
            var brand = _brandService.GetAllBrandsAsIQueryable().Where(o => o.Id == id).SingleOrDefault();

            if(brand == null)
            {
                _notificationService.ErrorNotification("Marka bulunamadı.");
                return RedirectToAction("BlockBrand");
            }


            _passiveProductService.Insert(new PassiveProduct()
            {
                CreatedAt = DateTime.Now,
                EntityId = brand.Id,
                Marketplace = Marketplace.Trendyol,
                PassiveType = PassiveEntityType.BRAND
            });

            _notificationService.SuccessNotification("Marka seçili pazaryeri için pasife alındı.");
            AddBrandToUpdateQueueById(id, Marketplace.Trendyol);

            return RedirectToAction("BlockBrand");
        }

        public IActionResult BlockedBrands(string search, int pageNumber = 1, int pageSize = 25)
        {
            var blockedBrandIds = _passiveProductService.GetAllAsIQueryable().Where(o => o.PassiveType == PassiveEntityType.BRAND).Select(o => o.EntityId);
            var brands = _brandService.GetAllBrandsAsIQueryable();
            var blockedBrands = brands.Where(o => blockedBrandIds.Contains(o.Id));

            if (!string.IsNullOrWhiteSpace(search))
                blockedBrands = blockedBrands.Where(o => o.Name == search);

            return View(blockedBrands.ToPagedList(pageNumber, pageSize));
        }

        public IActionResult BlockProduct(string search, int pageNumber = 1, int pageSize = 25)
        {
            var products = _productService.GetAllProductsAsIQueryable();
            var blockedProductIds = _passiveProductService.GetAllAsIQueryable().Where(o => o.PassiveType == PassiveEntityType.PRODUCT).Select(o => o.EntityId);
            var nonBlockedProducts = products.Where(o => !blockedProductIds.Contains(o.Id));

            if (!string.IsNullOrWhiteSpace(search))
                nonBlockedProducts = nonBlockedProducts.Where(o => o.Name.Contains(search.Trim()) || o.SKU.Contains(search.Trim()));

            return View(nonBlockedProducts.ToPagedList(pageNumber, pageSize));
        }


        [HttpPost]
        public IActionResult BlockProductById(int id)
        {
            var product = _productService.GetProductById(id);

            if (product == null)
            {
                _notificationService.ErrorNotification("Ürün bulunamadı.");
                return RedirectToAction("BlockProduct");
            }

            _passiveProductService.Insert(new PassiveProduct()
            {
                CreatedAt = DateTime.Now,
                EntityId = product.Id,
                Marketplace = Marketplace.Trendyol,
                PassiveType = PassiveEntityType.PRODUCT
            });

            _notificationService.SuccessNotification("Ürün seçili pazaryeri için pasife alındı.");
            AddProductToUpdateQueueById(id, Marketplace.Trendyol);
            return RedirectToAction("BlockProduct");
        }

        public IActionResult BlockedProducts(string search, int pageNumber = 1, int pageSize = 25)
        {
            var blockedProductIds = _passiveProductService.GetAllAsIQueryable().Where(o => o.PassiveType == PassiveEntityType.PRODUCT).Select(o => o.EntityId);
            var products = _productService.GetAllProductsAsIQueryableNoTracking();
            var blockedProducts = products.Where(o => blockedProductIds.Contains(o.Id));

            if (!string.IsNullOrWhiteSpace(search))
                blockedProducts = blockedProducts.Where(o => o.Name == search);

            return View(blockedProducts.ToPagedList(pageNumber, pageSize));
        }
        #endregion
    }
}
