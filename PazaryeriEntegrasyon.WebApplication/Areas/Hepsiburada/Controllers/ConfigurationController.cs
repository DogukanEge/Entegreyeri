using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.Controllers
{
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService<HepsiburadaConfiguration> _configService;
        private readonly IProductService _productService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IPublishedProductService _publishedProductService;
        public ConfigurationController(IConfigurationService<HepsiburadaConfiguration> configService,
                                       IProductService productService,
                                       IUpdateQueueService updateQueueService,
                                       IPublishedProductService publishedProductService)
        {
            _configService = configService;
            _productService = productService;
            _updateQueueService = updateQueueService;
            _publishedProductService = publishedProductService;
        }

        public IActionResult Index()
        {
            var model = _configService.GetConfigration();

            return View(model ?? new HepsiburadaConfiguration());
        }

        public IActionResult Save(HepsiburadaConfiguration config)
        {
            var existingConfig = _configService.GetConfigration();
            if (existingConfig == null)
            {
                _configService.AddConfiguration(config);
                return RedirectToAction("Index");
            }

            var publishedProducts = _publishedProductService.GetPublishedProductsForMarketplace(Marketplace.Hepsiburada);

            List<UpdateQueue> updateQueues = new List<UpdateQueue>();

            foreach (var product in publishedProducts)
            {
                if (!_updateQueueService.ExistsInQueue(Marketplace.Hepsiburada, product.ProductVariantId))
                    updateQueues.Add(new UpdateQueue()
                    {
                        Marketplace = (int)Marketplace.Hepsiburada,
                        ProductId = product.ProductId,
                        ProductVariantId = product.ProductVariantId
                    });
            }

            _updateQueueService.Insert(updateQueues);

            existingConfig.ActivityColumn = config.ActivityColumn;
            existingConfig.ActivityValue = config.ActivityValue;
            existingConfig.APIPassword = config.APIPassword;
            existingConfig.APIUsername = config.APIUsername;
            existingConfig.MerchantId = config.MerchantId;
            existingConfig.CargoCompany1 = config.CargoCompany1;
            existingConfig.CargoCompany2 = config.CargoCompany2;
            existingConfig.KasaName = config.KasaName;
            existingConfig.OdemeTipi = config.OdemeTipi;
            existingConfig.PersonelKod = config.PersonelKod;
            existingConfig.PriceAdjustmentPercentage = config.PriceAdjustmentPercentage;
            existingConfig.ProductIntegration = config.ProductIntegration;
            existingConfig.SaticiKod = config.SaticiKod;
            existingConfig.StartIntegration = config.StartIntegration;
            existingConfig.EnableCustomKgDs = config.EnableCustomKgDs;

            if (config.EnableDefaultWarrantyPeriod && config.DefaultWarrantyPeriod != null)
            {
                existingConfig.DefaultWarrantyPeriod = config.DefaultWarrantyPeriod;
                existingConfig.EnableDefaultWarrantyPeriod = config.EnableDefaultWarrantyPeriod;
            }

            if(config.EnableDefautlShipmentPeriod && config.DefaultShipmentPeriod != null)
            {
                existingConfig.DefaultShipmentPeriod = config.DefaultShipmentPeriod;
                existingConfig.EnableDefautlShipmentPeriod = config.EnableDefautlShipmentPeriod;
            }

            if(existingConfig.EnableDefaultWarrantyPeriod && !config.EnableDefaultWarrantyPeriod)
            {
                existingConfig.EnableDefaultWarrantyPeriod = false;
                existingConfig.DefaultWarrantyPeriod = null;
            }

            if(existingConfig.EnableDefautlShipmentPeriod && !config.EnableDefautlShipmentPeriod)
            {
                existingConfig.EnableDefautlShipmentPeriod = config.EnableDefautlShipmentPeriod;
                existingConfig.DefaultShipmentPeriod = null;
            }

            _configService.UpdateConfiguration(existingConfig);
            return RedirectToAction("Index");
        }
    }
}
