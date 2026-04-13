using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly ITrendyolShippingService _trendyolShippingService;
        private readonly IProductService _productService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IPublishedProductService _publishedProductService;

        public ConfigurationController(IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                       ITrendyolShippingService trendyolShippingService,
                                       IProductService productService,
                                       IUpdateQueueService updateQueueService,
                                       IPublishedProductService publishedProductService)
        {
            _trendyolConfigurationService = trendyolConfigurationService;
            _trendyolShippingService = trendyolShippingService;
            _productService = productService;
            _updateQueueService = updateQueueService;
            _publishedProductService = publishedProductService;
        }


        public IActionResult Index()
        {
            var configuration = _trendyolConfigurationService.GetConfigration();

            List<ShipmentProvider> shippingProviders = new List<ShipmentProvider>();

            //try
            //{
            //    shippingProviders = _trendyolShippingService.GetShipmentProviders();
            //}
            //catch (Exception ex)
            //{
            //    return ErrorPage("Trendyoldan kargo bilgileri çekilemedi. Lütfen daha sonra tekrar deneyiniz");
            //}

            TrendyolConfigVM configVM = new TrendyolConfigVM()
            {
                TrendyolConfiguration = configuration ?? new TrendyolConfiguration(),
                ShipmentProviders = shippingProviders
            };

            return View(configVM);
        }

        public IActionResult Save([Bind(Prefix = "TrendyolConfiguration")] TrendyolConfiguration configuration)
        {
            var config = _trendyolConfigurationService.GetConfigration();

            if (configuration.ShippingProviderId != 0)
            {
                var providers = _trendyolShippingService.GetShipmentProviders();
                var company = providers.Where(o => o.Id == configuration.ShippingProviderId).FirstOrDefault();
                configuration.ShippingProvider = company?.Name;
            }

            if(config == null)
            {
                _trendyolConfigurationService.AddConfiguration(configuration);
                return RedirectToAction("Index");
            }

            if (configuration.PriceAdjustmentPercentage != config.PriceAdjustmentPercentage)
            {
                var publishedProducts = _publishedProductService.GetPublishedProductsForMarketplace(Marketplace.Trendyol);

                List<UpdateQueue> updateQueues = new List<UpdateQueue>();

                foreach (var product in publishedProducts)
                {
                    if (!_updateQueueService.ExistsInQueue(Marketplace.Trendyol, product.ProductVariantId))
                        updateQueues.Add(new UpdateQueue()
                        {
                            Marketplace = (int)Marketplace.Trendyol,
                            ProductId = product.ProductId,
                            ProductVariantId = product.ProductVariantId
                        });
                }

                _updateQueueService.Insert(updateQueues);
            }
            
            var existingPrefix = config.EnablePreFix;
            var existingModelCodePrefix = config.EnableModelCodePrefix;

            config.ActivityColumn = configuration.ActivityColumn;
            config.ActivityValue = configuration.ActivityValue;
            config.APIPassword = configuration.APIPassword;
            config.APIUsername = configuration.APIUsername;
            config.PriceAdjustmentPercentage = configuration.PriceAdjustmentPercentage;
            config.SupplierId = configuration.SupplierId;
            config.StoreFrontCode = configuration.StoreFrontCode?.Trim();
            config.ShippingProviderId = configuration.ShippingProviderId;
            config.ShippingProvider = configuration.ShippingProvider;
            config.StartIntegration = configuration.StartIntegration;
            config.KasaName = configuration.KasaName;
            config.PersonelKod = configuration.PersonelKod;
            config.SaticiKod = configuration.SaticiKod;
            config.OdemeTipi = configuration.OdemeTipi;
            config.ProductIntegration = configuration.ProductIntegration;

            if(configuration.EnablePreFix && !string.IsNullOrEmpty(configuration.Prefix))
            {
                config.EnablePreFix = configuration.EnablePreFix;
                config.Prefix = configuration.Prefix.Trim();
            }

            if(existingPrefix && !configuration.EnablePreFix)
            {
                config.EnablePreFix = false;
                config.Prefix = string.Empty;
            }            
            
            if(configuration.EnableModelCodePrefix && !string.IsNullOrEmpty(configuration.ModelCodePrefix))
            {
                config.EnableModelCodePrefix = configuration.EnableModelCodePrefix;
                config.ModelCodePrefix = configuration.ModelCodePrefix.Trim();
            }

            if(existingModelCodePrefix && !configuration.EnableModelCodePrefix)
            {
                config.EnableModelCodePrefix = false;
                config.ModelCodePrefix = string.Empty;
            }

            _trendyolConfigurationService.UpdateConfiguration(config);
            return RedirectToAction("Index");
        }
    }
}
