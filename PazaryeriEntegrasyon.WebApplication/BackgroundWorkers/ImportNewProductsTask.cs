using PazaryeriEntegrasyon.WebApplication.Services.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{
    public class ImportNewProductsTask : IScheduledTask
    {
        private readonly IProductIntegrationService _productIntegrationService;


        public ImportNewProductsTask(IProductIntegrationService productIntegrationService)
        {
            _productIntegrationService = productIntegrationService;
        }

        public Task Invoke()
        {
            _productIntegrationService.Start();

            return Task.CompletedTask;
        }
    }
}
