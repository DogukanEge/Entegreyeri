using Korgun;
using Korgun.Common.Exceptions;
using Korgun.Model;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Integration
{
    public class ProductIntegrationService : IProductIntegrationService
    {
        private readonly IKorgunService _korgunService;
        private readonly IColumnMappingService _columnMappingService;
        private readonly IBrandService _brandService;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly ISQLErorrLogging _sqlErrorLogging;
        private readonly IIntegrationInfoService _integrationInfoService;
        private readonly IConfigurationService<KorgunConfiguration> _korgunConfigService;

        #region Properties
        private readonly KorgunConfiguration korgunConfiguration;
        #endregion
        public ProductIntegrationService(IKorgunService korgunService,
                                        IColumnMappingService columnMappingService,
                                        IBrandService brandService,
                                        ICategoryService categoryService,
                                        IProductService productService,
                                        Factory.KorgunEntegrasyonFactory korgunEntegrasyonFactory,
                                        ISQLErorrLogging sqlErrorLogging,
                                        IIntegrationInfoService integrationInfoService,
                                        IConfigurationService<KorgunConfiguration> korgunConfigService)
        {
            _korgunService = korgunService;
            _columnMappingService = columnMappingService;
            _brandService = brandService;
            _categoryService = categoryService;
            _productService = productService;
            _sqlErrorLogging = sqlErrorLogging;
            _integrationInfoService = integrationInfoService;
            _korgunConfigService = korgunConfigService;
            korgunConfiguration = korgunConfigService.GetConfigration();
        }

        public void Start()
        {
            
            var sw = new Stopwatch();
            sw.Start();
            var startDate = DateTime.Now;

            if(korgunConfiguration == null)
            {
                _integrationInfoService.Insert(new IntegrationInfo()
                {
                    AdminComment = "Korgün bilgileri bulunamadı. Entegrasyon çalışmayacak!",
                    CompletedWihoutExceptions = true,
                    EndDate = DateTime.Now,
                    StartDate = startDate,
                    IntegrationType = (int)IntegrationType.IMPORT_NEW_PRODUCTS,
                    RunTimeSpan = sw.Elapsed,
                });
                return;
            }

            if (!korgunConfiguration.StartIntegration)
            {
                _integrationInfoService.Insert(new IntegrationInfo()
                {
                    AdminComment = "Korgün entegrasyonu aktif değil. Entegrasyon çalışmayacak!",
                    CompletedWihoutExceptions = true,
                    EndDate = DateTime.Now,
                    StartDate = startDate,
                    IntegrationType = (int)IntegrationType.IMPORT_NEW_PRODUCTS,
                    RunTimeSpan = sw.Elapsed,
                });
                return;
            }

            if (korgunConfiguration.KGWSVersion == 0)
            {
                _integrationInfoService.Insert(new IntegrationInfo()
                {
                    AdminComment = "Korgün web servis versiyonu seçili değil. Entegrasyon çalışmayacak!",
                    CompletedWihoutExceptions = true,
                    EndDate = DateTime.Now,
                    StartDate = startDate,
                    IntegrationType = (int)IntegrationType.IMPORT_NEW_PRODUCTS,
                    RunTimeSpan = sw.Elapsed,
                });
                return;
            }

            IntegrationInfo integrationInfo = new IntegrationInfo();
            integrationInfo.IntegrationType = (int)IntegrationType.IMPORT_NEW_PRODUCTS;
            List<RunTimeInfo> runTimeInfos = new List<RunTimeInfo>();

            try
            {
                runTimeInfos.Add(CheckForNewBrandsInKorgun());
                runTimeInfos.Add(CheckForNewCategoriesInKorgun(out List<Product> korgunProducts));
                runTimeInfos.Add(CheckForNewProducts(korgunProducts));
            }
            catch(Exception ex)
            {
                sw.Stop();
                integrationInfo.CompletedWihoutExceptions = false;
                integrationInfo.AdminComment = "Bekleyenmeyen bir hata oluştu. Entegrasyon kesildi.";
                integrationInfo.RunTimeSpan = sw.Elapsed;
                integrationInfo.StartDate = startDate;
                integrationInfo.EndDate = DateTime.Now;
                integrationInfo.ErrorMsg = ex.Message;
                integrationInfo.ErrorStackTrace = ex.StackTrace;
                integrationInfo.CompletedWithoutErrors = false;

                if (runTimeInfos.Count > 0)
                    integrationInfo.RunTimeInfos = runTimeInfos;

                _integrationInfoService.Insert(integrationInfo);
                return;
            }

            var adminMsg = "Ürün entegrasyonu tamamlandı.";
            var finishedWithoutErrors = true;

            if(runTimeInfos.Select(o => o.FinishedWithoutExceptions).Contains(false))
            {
                finishedWithoutErrors = false;
                adminMsg = "Entegrasyon hatalarla tamamlandı. Detayları kontrol edin";
            }

            sw.Stop();

            integrationInfo.CompletedWihoutExceptions = true;
            integrationInfo.AdminComment = adminMsg;
            integrationInfo.RunTimeSpan = sw.Elapsed;
            integrationInfo.StartDate = startDate;
            integrationInfo.EndDate = DateTime.Now;
            integrationInfo.RunTimeInfos = runTimeInfos;
            integrationInfo.CompletedWithoutErrors = finishedWithoutErrors;

            _integrationInfoService.Insert(integrationInfo);
        }

        public RunTimeInfo CheckForNewBrandsInKorgun()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            var columnMappings = _columnMappingService.GetMapping();

            var brandsInKorgun = _korgunService.GetKorgunBrands(columnMappings.BrandColumn);

            int brandsCount = 0;

            try
            {
                brandsCount = _brandService.GetAllBrandsAsIQueryable().Count();
            }
            catch(KorgunClientException ex)
            {
                _sqlErrorLogging.LogKorgunException(new KorgunException()
                {
                    Action = "FETCH_BRANDS",
                    Date = DateTime.Now,
                    ErrorMessage = ex.Message,
                    ErrorStackTrace = ex.StackTrace
                });

                return new RunTimeInfo()
                {
                    AdminComment = "Markalar çekilirken hata oluştu.",
                    CheckedSystem = (int)Platform.KORGUN,
                    FinishedWithoutExceptions = false,
                    Operation = (int)OperationType.CHECK_FOR_NEW_BRANDS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.Elapsed
                };
            }

            var brandCountInKorgun = brandsInKorgun.Count();

            //yeni kategori eklenmiş
            if (brandsCount != brandCountInKorgun)
            {
                var existingBrands = _brandService.GetAllBrandsAsIQueryable().ToList();

                var newCategoriesKorgunKod = brandsInKorgun.Select(o => o.Name).Except(existingBrands.Select(o => o.Name));

                List<Models.Brand> newBrands = new List<Models.Brand>();

                foreach (var categoryKgKod in newCategoriesKorgunKod)
                {
                    var newBrand = brandsInKorgun.Where(o => o.Name == categoryKgKod).FirstOrDefault();
                    newBrands.Add(newBrand);
                }

                if (newBrands != null && newBrands.Count > 0)
                    _brandService.InsertBrands(newBrands);
            }

            sw.Stop();

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.KORGUN,
                Operation = (int)OperationType.CHECK_FOR_NEW_BRANDS,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = "Yeni markaların kontrolü tamamlandı.",
                FinishedWithoutExceptions = true
            });
        }

        public RunTimeInfo CheckForNewCategoriesInKorgun(out List<Product> korgunProducts)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            var columnMappings = _columnMappingService.GetMapping();
            korgunProducts = new List<Product>();

            List<Category> categoriesInKorgun = new List<Category>();

            try
            {
                categoriesInKorgun = _korgunService.GetKorgunCategories(columnMappings.CategoryColumn, out korgunProducts);
            }
            catch(KorgunClientException ex)
            {
                _sqlErrorLogging.LogKorgunException(new KorgunException()
                {
                    Action = "FETCH_CATEGORIES",
                    Date = DateTime.Now,
                    ErrorMessage = ex.Message,
                    ErrorStackTrace = ex.StackTrace
                }); 
                
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.KORGUN,
                    Operation = (int)OperationType.CHECK_FOR_NEW_CATEGORIES,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Yeni kategoriler kontrol edilirken hata oluştu.",
                    FinishedWithoutExceptions = false
                });

            }

            var existingCategorıes = _categoryService.GetCategoriesAsIQueryable().ToList();

            var newCategoriesKorgunKod = categoriesInKorgun.Select(o => o.KorgunKod).Except(existingCategorıes.Select(o => o.KorgunKod));

            List<Category> newCategories = new List<Category>();

            foreach (var categoryKgKod in newCategoriesKorgunKod)
            {
                var newCategory = categoriesInKorgun.Where(o => o.KorgunKod == categoryKgKod).FirstOrDefault();
                newCategories.Add(newCategory);
            }

            if (newCategories != null)
                _categoryService.InsertCategories(newCategories);

            sw.Stop();

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.KORGUN,
                Operation = (int)OperationType.CHECK_FOR_NEW_CATEGORIES,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = "Yeni kategorilerin kontrolü tamamlandı",
                FinishedWithoutExceptions = true
            });
        }

        public RunTimeInfo CheckForNewProducts(List<Product> fetchedProducts)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            try
            {
                if (fetchedProducts == null || fetchedProducts.Count == 0)
                    fetchedProducts = _korgunService.GetProductsWithoutPictures();
            }
            catch(KorgunClientException ex)
            {
                _sqlErrorLogging.LogKorgunException(new KorgunException()
                {
                    Action = "FETCH_PRODUCTS",
                    Date = DateTime.Now,
                    ErrorMessage = ex.Message,
                    ErrorStackTrace = ex.StackTrace
                });

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.KORGUN,
                    Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    AdminComment = "Yeni ürünler korgünden çekilemedi.",
                    FinishedWithoutExceptions = false
                });
            }

            var productsWithExistingBarcodes = new List<string>();
            var existinProductSKUs = _productService.GetAllProductsAsIQueryable().Select(o => o.SKU.Trim()).ToList();

            //yeni ürün SKU larını çektik
            var newProductSKUs = fetchedProducts.Select(o => o.SKU.Trim()).Except(existinProductSKUs).ToList();
            if (newProductSKUs.Count > 0)
            {

                //her sku için listeden yeni ürün çekip veri tabanına kaydettik
                foreach (var newProductSKU in newProductSKUs)
                {
                    var product = fetchedProducts.Where(o => o.SKU.Trim() == newProductSKU).FirstOrDefault();
                    if (product == null)
                        continue;

                    //ürün resimsiz olduğu için resimli olarak tekrar çekiyoruz
                    ICollection<Product> productWithPictures = null;
                    try
                    {
                        productWithPictures = _korgunService.GetProductsBySKod(product.SKU, true);
                    }
                    catch(KorgunClientException ex)
                    {
                        continue;
                    }

                    foreach (var newProduct in productWithPictures)
                    {
                        var variantsWithExistingBarcodes = new List<ProductVariant>();
                        foreach(var variant in newProduct.ProductVariants)
                        {
                            if (_productService.BarcodeExists(variant.Barcode))
                            {
                                variantsWithExistingBarcodes.Add(variant);
                                productsWithExistingBarcodes.Add(variant.Barcode);
                            }

                            variant.ProductType = (int)ProductType.Simple;
                        }

                        variantsWithExistingBarcodes.ForEach(item => newProduct.ProductVariants.Remove(item));
                    }

                    _productService.InsertProduct(productWithPictures);
                }
            }

            var variantCountInKorgun = fetchedProducts.Sum(o => o.ProductVariants.Count());
            var variantCountInSystem = _productService.GetAllProductsAsIQueryable().Sum(o => o.ProductVariants.Count());


            //yeni varyantlar var
            if (variantCountInSystem != variantCountInKorgun)
            {
                var existinProductVariantBarcodes = _productService.GetAllProductsAsIQueryable().SelectMany(o => o.ProductVariants.Select(v => v.Barcode)).ToList();

                var newVariantBarcodes = fetchedProducts.SelectMany(o => o.ProductVariants.Select(v => v.Barcode)).Except(existinProductVariantBarcodes).ToList();

                foreach (var newVariantBarcode in newVariantBarcodes)
                {
                    var newVariant = fetchedProducts.SelectMany(o => o.ProductVariants.Where(v => v.Barcode == newVariantBarcode)).FirstOrDefault();

                    Product productVar = null;
                    //Parentı bulmak için ürünü barkoddan çekerek product hale tekrar dönüştürdük
                    try
                    {
                        productVar = _korgunService.GetProductByBarcode(newVariant.Barcode, false);
                    }
                    catch(KorgunClientException ex)
                    {
                        continue;
                    }

                    var existingParentProductId = _productService.GetAllProductsAsIQueryable().Where(o => o.SKU == productVar.SKU.Trim()).Select(o => o.Id).FirstOrDefault();

                    var existingParentProductSKU = _productService.GetAllProductsAsIQueryable().Where(o => o.SKU == productVar.SKU.Trim()).Select(o => o.SKU).FirstOrDefault();

                    newVariant.ParentProductId = existingParentProductId;

                    newVariant.ProductPictures = _korgunService.GetVariantPicture(newVariant, existingParentProductSKU);

                    if (!string.IsNullOrWhiteSpace(newVariant.Barcode))
                    {
                        if (!_productService.BarcodeExists(newVariant.Barcode))
                        {
                            _productService.InsertProductVariant(newVariant);
                        }
                        else
                        {
                            productsWithExistingBarcodes.Add(newVariant.Barcode);
                        }
                    }
                }
            }

            sw.Stop();

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.KORGUN,
                Operation = (int)OperationType.CHECK_FOR_NEW_PRODUCTS,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                AdminComment = productsWithExistingBarcodes.Count == 0 ? "Yeni ürünlerin kontrolü tamamlandı." : string.Join("Barkod çakışması saptandı: \n", productsWithExistingBarcodes),
                FinishedWithoutExceptions = productsWithExistingBarcodes.Count == 0,
            });
        }
    }
}
