using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.DTO;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using PazaryeriEntegrasyon.WebApplication.Util.ModelValidations;
using PazaryeriEntegrasyon.WebApplication.ViewModels;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Controllers
{
    public class ProductsController : BaseController
    {
        #region Properties
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly IKorgunService _korgunService;
        private readonly IPriceAdjustmentService _priceAdjustmentService;
        private readonly IActiveMarketplaceService _activeMarketplaceService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly ITrendyolMappingServices _trendyolMappingService;
        #endregion

        #region Ctor
        public ProductsController(IProductService productService,
                                 ICategoryService categoryService,
                                 IBrandService brandService,
                                 IKorgunService korgunService,
                                 IPriceAdjustmentService priceAdjustmentService,
                                 IActiveMarketplaceService activeMarketplaceService,
                                 IUpdateQueueService updateQueueService,
                                 IPublishedProductService publishedProductService,
                                 ITrendyolMappingServices trendyolMappingService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
            _korgunService = korgunService;
            _priceAdjustmentService = priceAdjustmentService;
            _activeMarketplaceService = activeMarketplaceService;
            _updateQueueService = updateQueueService;
            _publishedProductService = publishedProductService;
            _trendyolMappingService = trendyolMappingService;
        }
        #endregion

        #region Methods
        public IActionResult List(int? pageNumber = 1, int? pageSize = 25,
                                 string hideOutOfStock = "off", int? brandSelect = null, int? categorySelect = null,
                                 string barcode = null, string sku = null)
        {
            var data = _productService.GetAllProductsAsIQueryable();

            if (data.Count() == 0) 
            {
                return RedirectToAction("FetchProducts");
            }

            if (!string.IsNullOrWhiteSpace(sku))
            {
                ViewBag.FilterSKU = sku;
                data = data.Where(o => o.SKU.Contains(sku));
            }

            if (!string.IsNullOrWhiteSpace(barcode))
            {
                ViewBag.FilterBarcode = barcode;
                data = data.Where(o => o.ProductVariants.Select(v => v.Barcode).Contains(barcode));
            }

            if (brandSelect != null)
            {
                ViewBag.FilterBrand = brandSelect;
                data = data.Where(o => o.KorgunBrandId == brandSelect);
            }

            if (categorySelect != null)
            {
                ViewBag.FilterCategory = categorySelect;
                data = data.Where(o => o.CategoryId == categorySelect);
            }

            data = data.Include(o => o.ProductVariants).ThenInclude(y => y.ProductPictures).Include(o => o.Category).Include(o => o.KorgunBrand);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult UpdateProduct(int newCategoryId, int productId)
        {
            var newCategory = _categoryService.GetCategoryById(newCategoryId);

            if(newCategory == null)
            {
                return new JsonResult(new
                {
                    Value = "Kategori bulunamadı",
                    StatusCode = 400
                });
            }

            var product = _productService.GetProductById(productId);

            _trendyolMappingService.RemoveAttributeMappingsForProduct(productId);

            product.Category = newCategory;

            _productService.UpdateProduct(product);

            return new JsonResult(new
            {
                Value = "Kategori güncellendi.",
                StatusCode = 200
            });
        }

        public IActionResult Details(int Id)
        {
            var vm = new ProductDetailsVM();

            var product = _productService.GetAllProductsAsIQueryable()
                          .Where(o => o.Id == Id)
                          .Include(o => o.Category)
                          .Include(o => o.KorgunBrand)
                          .SingleOrDefault();

            if (product == null)
                return ErrorPage("Ürün bulunamadı.");

            vm.Categories = _categoryService.GetAllCategories();

            var priceAdjustments = _priceAdjustmentService.GetAllCategoryPriceAdjustments()
                                   .Where(o => o.CategoryId == product.CategoryId)
                                   .ToList();


            vm.Product = product;

            vm.CategoryPriceAdjustments = priceAdjustments;

            return View(vm);
        }

        public IActionResult ProductVariantDetails(int parentProductId)
        {
            var vm = new List<ProductVariantDetailsVM>();

            var productVariants = _productService.GetAllProductVariants().Where(o => o.ParentProductId == parentProductId)
                          .Include(o => o.ProductPictures)
                          .Include(o => o.TrendyolAttributeMappings)
                          .Include(o => o.HepsiburadaAttributeMapings)
                          .Include(o => o.ParentProduct)
                          .Include(o => o.DerivedFromVariant)
                          .ToList();
        
            if (productVariants.Count() == 0)
                return ErrorPage("Ürüne ait varyant bulunamadı.");

            var priceAdjustments = _priceAdjustmentService.GetProductPriceAdjustmentsForProductVariants(productVariants.Select(o => o.Id).ToList());

            foreach(var variant in productVariants)
            {
                vm.Add(new ProductVariantDetailsVM()
                {
                    ProductVariant = variant,
                    MarketplaceProductPrices = priceAdjustments.Where(o => o.ProductVariantId == variant.Id).ToList()
                });
            }

            return PartialView("_ProductVariantDetails", vm);
        }

        [HttpPost]
        public JsonResult SavePriceAdjustment([FromBody] ProductPriceAdjustForAllDTO productPriceAdjustForAll)
        {
            if (productPriceAdjustForAll == null)
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Fiyat eşleştirmesi boş"
                });

            if (productPriceAdjustForAll.SalePrice != null && productPriceAdjustForAll.ListPrice != null)
            {
                if (productPriceAdjustForAll.SalePrice > productPriceAdjustForAll.ListPrice)
                {
                    return new JsonResult(new
                    {
                        StatusCode = 400,
                        Value = "Liste fiyatı satış fiyatından büyük olamaz."
                    });
                }
            }

            if (productPriceAdjustForAll.SalePrice == null && productPriceAdjustForAll.ListPrice == null && (productPriceAdjustForAll.AdjustmentPercentage == null || productPriceAdjustForAll?.AdjustmentPercentage == 0))
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Eşleştirme geçerli değil"
                });
            }

            if(productPriceAdjustForAll.Marketplaces.Count == 0)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Pazaryeri seçimi yapmadınız."
                });
            }


            var msg = "";
            //yüzdelik var
            if (productPriceAdjustForAll?.AdjustmentPercentage > 0)
            {
                productPriceAdjustForAll.ListPrice = null;
                productPriceAdjustForAll.SalePrice = null;
                msg = $"{productPriceAdjustForAll.AdjustmentPercentage} yüzdelik artış eklendi.";
            }
            //yüzdelik yok hem satış hem liste fiyatı var
            else if ((productPriceAdjustForAll.SalePrice != null || productPriceAdjustForAll.SalePrice > 0) && (productPriceAdjustForAll.ListPrice != null || productPriceAdjustForAll.ListPrice > 0))
            {
                msg += $"Kaydedilen liste fiyatı: {productPriceAdjustForAll.ListPrice}\nKaydedilen satış fiyatı: {productPriceAdjustForAll.SalePrice}";
            }
            //yüzdelik yok liste fiyatı yok sadece satış fiyatı var
            else if (productPriceAdjustForAll.SalePrice != null || productPriceAdjustForAll.SalePrice > 0)
            {
                msg = $"Kaydedilen satış fiyatı: {productPriceAdjustForAll.SalePrice}";
            }
            else
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Eşleştirme geçerli değil"
                });
            }

            if (productPriceAdjustForAll.SameAdjustmentForVariants)
            {
                var variantEntity = _productService.GetAllProductVariantsNoTracking().Where(o => o.Id == productPriceAdjustForAll.ProductVariantId).FirstOrDefault();

                if(variantEntity == null)
                {
                    return new JsonResult(new
                    {
                        StatusCode = 400,
                        Value = "Ürün bulunamadı."
                    });
                }
                var productVariants = _productService.GetAllProductsAsIQueryable().Where(o => o.Id == variantEntity.ParentProductId).Select(o => o.ProductVariants).First();

                var newAdjustments = new List<MarketplaceProductPrice>();
                var updatedAdjustments = new List<MarketplaceProductPrice>();


                foreach (var variant in productVariants)
                {
                    foreach(var marketplace in productPriceAdjustForAll.Marketplaces)
                    {
                        var existingAdjustForVariant = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplace(variant.Id, marketplace);

                        if (existingAdjustForVariant == null)
                        {
                            newAdjustments.Add(new MarketplaceProductPrice()
                            {
                                Marketplace = (int)marketplace,
                                AdjustmentPercentage = productPriceAdjustForAll.AdjustmentPercentage,
                                SalePrice = productPriceAdjustForAll.SalePrice,
                                ListPrice = productPriceAdjustForAll.ListPrice,
                                ProductVariantId = variant.Id
                            });
                        }
                        else
                        {
                            existingAdjustForVariant.AdjustmentPercentage = productPriceAdjustForAll.AdjustmentPercentage;
                            existingAdjustForVariant.SalePrice = productPriceAdjustForAll.SalePrice;
                            existingAdjustForVariant.ListPrice = productPriceAdjustForAll.ListPrice;
                            updatedAdjustments.Add(existingAdjustForVariant);
                        }
                    }
                }

                if (newAdjustments.Count > 0)
                    _priceAdjustmentService.InsertMarketplaceProductPrice(newAdjustments);

                if (updatedAdjustments.Count > 0)
                    _priceAdjustmentService.UpdateMarketplaceProductPrice(updatedAdjustments);

                //güncellemeleri queue ya ekle
                foreach(var item in productVariants)
                {
                    foreach(var marketplace in productPriceAdjustForAll.Marketplaces)
                    {
                        if (_publishedProductService.IsProductVariantPublished(marketplace, item.Id))
                        {
                            if (!_updateQueueService.ExistsInQueue(marketplace, item.Id))
                            {
                                _updateQueueService.Insert(new UpdateQueue()
                                {
                                    ProductId = item.ParentProductId,
                                    ProductVariantId = item.Id,
                                    Marketplace = (int)marketplace
                                });
                            }
                        }
                    }
                }
               
                return new JsonResult(new
                {
                    StatusCode = 200,
                    Value = msg
                });
            }
            else
            {
                foreach (var marketplace in productPriceAdjustForAll.Marketplaces)
                {
                    var existingAdjustForVariant = _priceAdjustmentService.GetMarketplaceProductPriceForMarketplace(productPriceAdjustForAll.ProductVariantId, marketplace);
                    var variant = _productService.GetAllProductVariantsNoTracking().Where(o => o.Id == productPriceAdjustForAll.ProductVariantId).FirstOrDefault();

                    if(variant == null)
                    {
                        return new JsonResult(new
                        {
                            StatusCode = 400,
                            Value = "Ürün bulunamadı."
                        });
                    }

                    if (existingAdjustForVariant == null)
                    {
                        _priceAdjustmentService.InsertMarketplaceProductPrice(new MarketplaceProductPrice()
                        {
                            Marketplace = (int)marketplace,
                            AdjustmentPercentage = productPriceAdjustForAll.AdjustmentPercentage,
                            SalePrice = productPriceAdjustForAll.SalePrice,
                            ListPrice = productPriceAdjustForAll.ListPrice,
                            ProductVariantId = productPriceAdjustForAll.ProductVariantId
                        });
                    }
                    else
                    {
                        existingAdjustForVariant.AdjustmentPercentage = productPriceAdjustForAll.AdjustmentPercentage;
                        existingAdjustForVariant.SalePrice = productPriceAdjustForAll.SalePrice;
                        existingAdjustForVariant.ListPrice = productPriceAdjustForAll.ListPrice;
                        _priceAdjustmentService.UpdateMarketplaceProductPrice(existingAdjustForVariant);
                    }

                    if (_publishedProductService.IsProductVariantPublished(marketplace, productPriceAdjustForAll.ProductVariantId))
                    {
                        if (!_updateQueueService.ExistsInQueue(marketplace, productPriceAdjustForAll.ProductVariantId))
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



                return new JsonResult(new
                {
                    StatusCode = 200,
                    Value = msg
                });
            }
        }

        public JsonResult RemovePicture(int pictureId)
        {
            var pic = _productService.GetPictureById(pictureId);
            
            if(pic == null)
            {
                return new JsonResult(new
                {
                    StatusCode = 404,
                    Value = "Ürün resmi bulunamadı."
                });
            }

            _productService.RemovePicture(pic);

            return new JsonResult(new
            {
                StatusCode = 200,
                Value = "Ürün resmi kaldırıldı."
            });

        }

        public JsonResult UpdatePictureUrl(int pictureId, string pictureUrl)
        {
            var pic = _productService.GetPictureById(pictureId);

            if (pic == null)
            {
                return new JsonResult(new
                {
                    StatusCode = 404,
                    Value = "Ürün resmi bulunamadı."
                });
            }

            pic.URL = pictureUrl;

            _productService.UpdatePicture(pic);


            return new JsonResult(new
            {
                StatusCode = 200,
                Value = "Ürün resmi güncellendi."
            });
        }

        public IActionResult DerivedProduct(int parentProductId)
        {
            var product = _productService.GetAllProductsAsIQueryable()
                         .Where(o => o.Id == parentProductId)
                         .Include(o => o.ProductVariants)
                         .SingleOrDefault();

            if (product == null)
                return ErrorPage("Ürün bulunamadı");

            return PartialView("_DerivedProduct", product);
        }

        public JsonResult SaveDerivedProduct([FromBody]DerivedProductDTO derivedProductDTO)
        {
            if(derivedProductDTO == null)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Tüm gerekli alanları doldurun"
                });
            }

            if (!ModelState.IsValid)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = string.Join("\n", ModelStateHelpers.GetErrorListFromModelState(ModelState))
                });
            }

            var derivedVariant = new ProductVariant();
            var baseVariant = _productService.GetAllProductVariants().Where(o => o.Id == derivedProductDTO.ParentVariantId).Include(o => o.ProductPictures).SingleOrDefault();

            if(baseVariant == null)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Ana ürün bulunamadı"
                });
            }

            var barcodeExists = _productService.GetProductVariantByBardoce(derivedProductDTO.Barcode) != null;

            if (barcodeExists)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = "Barkod sistemde tanımlı. Başka bir barkod giriniz."
                });
            }

            try
            {
                derivedVariant = DerivedProductHelper.MapDTOToVariant(derivedProductDTO, baseVariant);
            }
            catch(ApplicationException ex)
            {
                return new JsonResult(new
                {
                    StatusCode = 400,
                    Value = ex.Message
                });
            }

            _productService.InsertProductVariant(derivedVariant);

            return new JsonResult(new
            {
                StatusCode = 200,
                Value = "Ürün başarıyla oluşturuldu. Oluşan ürünü kontrol ediniz."
            });
        }

        public IActionResult PriceAdjustmentForAllMarketplaces(int productVariantId)
        {
            var vm = new ProductPriceAdjustmentForAllMarketplacesVM();

            var existingAdjustments = _priceAdjustmentService.GetProductPriceAdjustmentsForProductVariant(productVariantId).Select(o => o.Marketplace);


            if (_activeMarketplaceService.TrendyolActive())
                vm.Marketplaces.Add(Marketplace.Trendyol);

            if (_activeMarketplaceService.HepsiburadaActive())
                vm.Marketplaces.Add(Marketplace.Hepsiburada);

            var productVariant = _productService.GetProductVariantById(productVariantId);

            if (productVariant == null)
                return ErrorPage("Ürün bulunamadı");

            vm.ProductVariant = productVariant;


            return View("_PriceAdjustmentForAllMarketplaces", vm);
        }


        #region Fetch Products From Korgun
        public IActionResult FetchProducts()
        {
            if (_productService.GetAllProductsAsIQueryable().Count() != 0)
                return RedirectToAction("List");

            var categoriesFetched = _categoryService.GetCategoriesAsIQueryable().Count() != 0;
            var brandsFetched = _brandService.GetAllBrandsAsIQueryable().Count() != 0;

            ViewBag.CategoriesFetched = categoriesFetched;
            ViewBag.BrandsFetched = brandsFetched;
            return View();
        }

        public IActionResult FetchProductsConfirm()
        {
            var categoriesFetched = _categoryService.GetCategoriesAsIQueryable().Count() != 0;
            var brandsFetched = _brandService.GetAllBrandsAsIQueryable().Count() != 0;

            if (!categoriesFetched || !brandsFetched)
                return RedirectToAction("FetchProducts");

            if (_productService.GetAllProductsAsIQueryable().Count() != 0)
                throw new Exception("ürün varken manuel ürün çekilemez");

            else
                _productService.InitKorgunProducts();

            return RedirectToAction("List");               
        }
        #endregion

        #endregion
    }
}