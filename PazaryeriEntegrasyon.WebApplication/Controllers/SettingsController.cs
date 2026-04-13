using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.External.Models;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Controllers
{
    public class SettingsController : BaseController
    {
        private readonly IColumnMappingService _columnMappingService;
        private readonly IBrandService _brandService;
        private readonly ICategoryService _categoryService;
        private readonly IConfigurationService<KorgunConfiguration> _korgunConfiguration;
        private readonly IProductService _productService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IKorgunIntegrationService _korgunIntegrationService;
        public SettingsController(IColumnMappingService columnMappingService,
                                  IBrandService brandService,
                                  ICategoryService categoryService,
                                  IConfigurationService<KorgunConfiguration> korgunConfiguration,
                                  IProductService productService,
                                  IPublishedProductService publishedProductService,
                                  IUpdateQueueService updateQueueService,
                                  IKorgunIntegrationService korgunIntegrationService
                                  )
        {
            _columnMappingService = columnMappingService;
            _brandService = brandService;
            _categoryService = categoryService;
            _korgunConfiguration = korgunConfiguration;
            _productService = productService;
            _publishedProductService = publishedProductService;
            _updateQueueService = updateQueueService;
            _korgunIntegrationService = korgunIntegrationService;
        }

        #region ColumnSettings

        public IActionResult ColumnSettings()
        {
            var columnMappings = _columnMappingService.GetMapping();

            if(columnMappings != null)
            {
                return View(columnMappings);
            }
            else
            {
                return View(new ColumnMapping());
            }
        }

        public async Task<IActionResult> SaveColumnMapping(ColumnMapping columnMapping)
        {
            var korgunConfig = _korgunConfiguration.GetConfigration();

            if (korgunConfig == null)
                return RedirectToAction("KorgunSettings");

            if(string.IsNullOrWhiteSpace(korgunConfig.WebServiceUrl))
                return RedirectToAction("KorgunSettings");


            if (columnMapping.Id == 0)
            {
                _brandService.InitKorgunBrands(columnMapping.BrandColumn);

                _categoryService.InitKorgunCategories(columnMapping.CategoryColumn);

                if(_brandService.GetAllBrandsAsIQueryable().Count() != 0 && _categoryService.GetCategoriesAsIQueryable().Count() != 0)
                    _columnMappingService.Insert(columnMapping);

            }
            else
            {
                _columnMappingService.Update(columnMapping);
            }




            return RedirectToAction("ColumnSettings");
        }

        #endregion

        public IActionResult KorgunSettings()
        {
            var configuration = _korgunConfiguration.GetConfigration();

            return View(configuration ?? new KorgunConfiguration());
        }

        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> SaveKorgunConfiguration(KorgunConfiguration korgunConfiguration)
        {
            var existingConfig = _korgunConfiguration.GetConfigration();
            var wsBaseUrl = korgunConfiguration.WebServiceUrl.Substring(0, korgunConfiguration.WebServiceUrl.LastIndexOf("/"));

            if (existingConfig == null)
            {
                if (korgunConfiguration.CDNActive)
                {
                    var info = new CompanyInfo()
                    {
                        ImageSourceURL = wsBaseUrl + '/' + korgunConfiguration.PictureBaseFolder,
                        Name = korgunConfiguration.CDNCompanyName,
                        ValidationKey = "0ae60b51-f20e-479a-8a6f-fd5c21c6142f"
                    };

                    var result = await External.EYCDNRequest.CreateCompanyOnCDN(info);

                    if (!result.IsSuccessStatusCode)
                    {
                        var responseContent = await result.Content.ReadAsStringAsync();
                        return ErrorPage($"CDN'de firma oluşturulurken hata oluştu. \nHata: {responseContent}");
                    }
                }
                if (korgunConfiguration.SafetyStockAmount > 0)
                    korgunConfiguration.UseSafetyStock = true;
                _korgunConfiguration.AddConfiguration(korgunConfiguration);

                return RedirectToAction("KorgunSettings");
            }
            var oldSafetyStock = existingConfig.UseSafetyStock;
            var cdnActive = existingConfig.CDNActive;
            existingConfig.Location = korgunConfiguration.Location;
            existingConfig.PictureBaseFolder = korgunConfiguration.PictureBaseFolder;
            existingConfig.WebServiceUrl = korgunConfiguration.WebServiceUrl;
            existingConfig.MusteriIlKod = korgunConfiguration.MusteriIlKod;
            existingConfig.MusteriIlceKod = korgunConfiguration.MusteriIlceKod;
            existingConfig.StartIntegration = korgunConfiguration.StartIntegration;
            existingConfig.KGWSVersion = korgunConfiguration.KGWSVersion;
            existingConfig.CDNActive = korgunConfiguration.CDNActive;
            existingConfig.ProductNameColumn = korgunConfiguration.ProductNameColumn;
            existingConfig.DefaultCurrencyTpe = korgunConfiguration.DefaultCurrencyTpe;
            existingConfig.BeautifyPrices = korgunConfiguration.BeautifyPrices;
            existingConfig.RenkKod = korgunConfiguration.RenkKod;
            existingConfig.SafetyStockAmount = korgunConfiguration.SafetyStockAmount;
            existingConfig.DefaultVergiNo = korgunConfiguration.DefaultVergiNo;
            existingConfig.DefaultVergiDaire = korgunConfiguration.DefaultVergiDaire;

            if(korgunConfiguration.EnableVirtualStock)
            {
                existingConfig.EnableVirtualStock = korgunConfiguration.EnableVirtualStock;
                existingConfig.VirtualStockCount = korgunConfiguration.VirtualStockCount;
                existingConfig.VirtualStockBreakdownCount = korgunConfiguration.VirtualStockBreakdownCount;
                _korgunIntegrationService.ProcessProductUpdates(out RunTimeInfo processForQueueRunTimeInfo);
            }
            else
            {
                existingConfig.EnableVirtualStock = korgunConfiguration.EnableVirtualStock;
                existingConfig.VirtualStockCount = 0;
                existingConfig.VirtualStockBreakdownCount = korgunConfiguration.VirtualStockBreakdownCount;
                _korgunIntegrationService.ProcessProductUpdates(out RunTimeInfo processForQueueRunTimeInfo);
            }


            if (korgunConfiguration.SafetyStockAmount > 0)
                existingConfig.UseSafetyStock = true;

            if (korgunConfiguration.SafetyStockAmount == 0)
                existingConfig.UseSafetyStock = false;

            if (existingConfig.UseSafetyStock && korgunConfiguration.SafetyStockAmount == 0)
                existingConfig.UseSafetyStock = false;

            if (oldSafetyStock != existingConfig.UseSafetyStock)
            {
                var publishedProducts = _publishedProductService.GetAll()
                    .Include(o => o.ProductVariant).ThenInclude(o => o.ParentProduct)
                    .ToList();
                var updateQueues = new List<UpdateQueue>();

                foreach (var product in publishedProducts)
                {
                    if(product.Marketplace == (int)Marketplace.Trendyol)
                    {
                        if (!_updateQueueService.ExistsInQueue(Marketplace.Trendyol, product.ProductVariantId))
                        {
                            updateQueues.Add(new UpdateQueue()
                            {
                                Marketplace = (int)Marketplace.Trendyol,
                                ProductId = product.ProductId,
                                ProductVariantId = product.ProductVariantId
                            });
                        }
                    }
                    else if(product.Marketplace == (int)Marketplace.Hepsiburada)
                    {
                        if (!_updateQueueService.ExistsInQueue(Marketplace.Hepsiburada, product.ProductVariantId))
                        {
                            updateQueues.Add(new UpdateQueue()
                            {
                                Marketplace = (int)Marketplace.Hepsiburada,
                                ProductId = product.ProductId,
                                ProductVariantId = product.ProductVariantId
                            });
                        }
                    }
                }

                _updateQueueService.Insert(updateQueues);
            }

            if (korgunConfiguration.CDNActive && !cdnActive && string.IsNullOrWhiteSpace(existingConfig.CDNCompanyName))
            {
                var info = new CompanyInfo()
                {
                    ImageSourceURL = wsBaseUrl + '/' + korgunConfiguration.PictureBaseFolder,
                    Name = korgunConfiguration.CDNCompanyName,
                    ValidationKey = "0ae60b51-f20e-479a-8a6f-fd5c21c6142f"
                };

                var result = await External.EYCDNRequest.CreateCompanyOnCDN(info);

                if (!result.IsSuccessStatusCode)
                {
                    var responseContent = await result.Content.ReadAsStringAsync();
                    return ErrorPage($"CDN'de firma oluşturulurken hata oluştu. \nHata: {responseContent}");
                }
            }

            if (string.IsNullOrWhiteSpace(existingConfig.CDNCompanyName))
            {
                existingConfig.CDNCompanyName = korgunConfiguration.CDNCompanyName;
            }

            //ürünler mevcut
            if (_productService.GetAllProductsAsIQueryable().Any())
            {
                //web servis linkine çek
                if(cdnActive && !korgunConfiguration.CDNActive)
                {
                    _productService.UpdatePictureURLs(wsBaseUrl + '/' + existingConfig.PictureBaseFolder, ApplicationDefaults.EntegreYeriCDNURL + '/' +  ApplicationDefaults.EntegreYeriCDNPictureFolderName + "/" + existingConfig.CDNCompanyName);
                }
                //cdn linkine çek
                else if(!cdnActive && korgunConfiguration.CDNActive)
                {
                    _productService.UpdatePictureURLs(ApplicationDefaults.EntegreYeriCDNURL + '/' + ApplicationDefaults.EntegreYeriCDNPictureFolderName + "/" + existingConfig.CDNCompanyName,  wsBaseUrl + '/' + existingConfig.PictureBaseFolder);
                }
            }

            _korgunConfiguration.UpdateConfiguration(existingConfig);
            return RedirectToAction("KorgunSettings");
        }
    }
}