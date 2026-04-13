using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Integration;
using PazaryeriEntegrasyon.WebApplication.ViewModels;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Controllers
{
    public class SystemController : BaseController
    {
        private static int _manualCoreIntegrationInProgress;
        private readonly IIntegrationInfoService _integrationInfoService;
        private readonly IMarketplaceRequestHistoryService _marketplaceRequestHistoryService;
        private readonly IIntegrationService _integrationService;
        private readonly IApplicationLifetime _appplicationLifetime;


        public SystemController(IIntegrationInfoService integrationInfoService,
                                IMarketplaceRequestHistoryService marketplaceRequestHistoryService,
                                IIntegrationService integrationService,
                                IApplicationLifetime appplicationLifetime)
        {
            _integrationInfoService = integrationInfoService;
            _marketplaceRequestHistoryService = marketplaceRequestHistoryService;
            _integrationService = integrationService;
            _appplicationLifetime = appplicationLifetime;
        }

        public IActionResult Integration()
        {
            var vm = new SystemIntegrationVM();

            var integrations = _integrationInfoService.GetIntegrationInfos();

            vm.CoreMarketplaceInfo = integrations.Where(o => o.IntegrationType == (int)IntegrationType.CORE_MARKETPLACE)
                .Include(o => o.RunTimeInfos)
                .OrderByDescending(o => o.StartDate)
                .FirstOrDefault();

            vm.ImportNewProductsInfo = integrations.Where(o => o.IntegrationType == (int)IntegrationType.IMPORT_NEW_PRODUCTS)
                .Include(o => o.RunTimeInfos)
                .OrderByDescending(o => o.StartDate)
                .FirstOrDefault();

            return View(vm);
        }


        public IActionResult IntegrationHistory(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var integrations = _integrationInfoService.GetIntegrationInfos();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                integrations = integrations.Where(o => o.AdminComment.Contains(search) || o.Id.ToString() == search);
            }

            integrations = integrations.Include(o => o.RunTimeInfos)
                           .OrderByDescending(o => o.StartDate);

            return View(integrations.ToPagedList((int)pageNumber, (int)pageSize));
        }


        public IActionResult RequestHistory(string search, int? pageNumber = 1, int? pageSize = 25, int? marketplace = null, int? processedAction = null)
        {
            IQueryable<MarketplaceRequestResult> data = null;

            if (marketplace == null)
                data = _marketplaceRequestHistoryService.GetMarketplaceRequestResults();

            if (marketplace != null)
                ViewBag.Marketplace = marketplace;

            if (marketplace == (int)Marketplace.Trendyol)
                data = _marketplaceRequestHistoryService.GetMarketplaceRequestHistory(Marketplace.Trendyol);

            if (marketplace == (int)Marketplace.Hepsiburada)
                data = _marketplaceRequestHistoryService.GetMarketplaceRequestHistory(Marketplace.Hepsiburada);


            if (data == null)
                return ErrorPage("Data null. Veri çekilmedi");

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.MarketplaceRequestItems.Select(z => z.Product.Name).Contains(search)
                || o.MarketplaceRequestItems.Select(v => v.Product.SKU).Contains(search)
                || o.MarketplaceRequestItems.Select(v => v.ProductVariant.Barcode).Contains(search)
                || o.RequestIDForChecks == search);
            }

            if(processedAction != null)
            {
                ViewBag.ProcessedAction = processedAction;
                data = data.Where(o => o.MarketplaceRequestItems.Select(a => a.ProcessedAction).Contains((int)processedAction));
            }

            data = data.OrderByDescending(o => o.Id);
            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public IActionResult RestartApplication()
        {
            _appplicationLifetime.StopApplication();
            return new JsonResult("Application shutting down.");
        }

        [HttpGet]
        [HttpPost]
        public IActionResult RunCoreIntegration()
        {
            if (System.Threading.Interlocked.CompareExchange(ref _manualCoreIntegrationInProgress, 1, 0) != 0)
            {
                return StatusCode(409, new
                {
                    success = false,
                    message = "Core integration zaten calisiyor. Mevcut islem tamamlandiktan sonra tekrar deneyin."
                });
            }

            try
            {
                _integrationService.Start();

                var latestIntegration = _integrationInfoService.GetIntegrationInfos()
                    .Where(o => o.IntegrationType == (int)IntegrationType.CORE_MARKETPLACE)
                    .OrderByDescending(o => o.StartDate)
                    .FirstOrDefault();

                return new JsonResult(new
                {
                    success = true,
                    message = latestIntegration?.AdminComment ?? "Core integration manually triggered."
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            finally
            {
                System.Threading.Interlocked.Exchange(ref _manualCoreIntegrationInProgress, 0);
            }
        }

        [HttpGet]
        [HttpPost]
        public IActionResult RunCoreIntegrationAsync()
        {
            if (System.Threading.Interlocked.CompareExchange(ref _manualCoreIntegrationInProgress, 1, 0) != 0)
            {
                return StatusCode(409, new
                {
                    success = false,
                    message = "Core integration zaten calisiyor. Mevcut islem tamamlandiktan sonra tekrar deneyin."
                });
            }

            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    _integrationService.Start();
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref _manualCoreIntegrationInProgress, 0);
                }
            });

            return new JsonResult(new
            {
                success = true,
                message = "Core integration arka planda baslatildi."
            });
        }
    }
}
