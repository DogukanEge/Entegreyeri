using Korgun.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Integration;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Admin.Controllers
{
    public class SystemController : BaseController
    {
        private readonly IKorgunService _korgunService;
        private readonly IProductService _productService;
        private readonly IProductIntegrationService _productIntegrationService;

        public SystemController(IKorgunService korgunService,
                                IProductService productService,
                                IProductIntegrationService productIntegrationService)
        {
            _korgunService = korgunService;
            _productService = productService;
            _productIntegrationService = productIntegrationService;
        }

        public IActionResult ResetPictures()
        {
            try
            {
                _productService.ResetPictures();
            }
            catch(KorgunClientException korgunException)
            {
                return ErrorPage($"Korgünden resimler çekilemedi. \nEx: {korgunException.Message}");
            }

            return RedirectToAction("Settings", "Integration", new { area = "Admin" });
        }


        public IActionResult FetchNewProducts()
        {
            _productIntegrationService.Start();

            return RedirectToAction("Settings", "Integration", new { area = "Admin" });
        }
    }
}
