using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Admin.Controllers
{
    public class Integration : BaseController
    {
        private readonly IConfigurationService<IntegrationConfiguration> _integrationConfigurationService;

        public Integration(IConfigurationService<IntegrationConfiguration> integrationConfigurationService)
        {
            _integrationConfigurationService = integrationConfigurationService;
        }

        public IActionResult Settings()
        {
            var config = _integrationConfigurationService.GetConfigration();

            return View(config ?? new IntegrationConfiguration());
        }

        public IActionResult SaveSettings(IntegrationConfiguration newConfig)
        {
            var existingConfig = _integrationConfigurationService.GetConfigration();

            if(existingConfig == null)
            {
                _integrationConfigurationService.AddConfiguration(newConfig);
                return RedirectToAction("Settings");
            }

            existingConfig.IsHepsiburadaActive = newConfig.IsHepsiburadaActive;
            existingConfig.IsTrendyolActive = newConfig.IsTrendyolActive;
            existingConfig.EndDate = newConfig.EndDate;
            _integrationConfigurationService.UpdateConfiguration(existingConfig);

            return RedirectToAction("Settings");
        }

    }
}
