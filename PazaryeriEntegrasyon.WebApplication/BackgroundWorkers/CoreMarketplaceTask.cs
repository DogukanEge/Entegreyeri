using PazaryeriEntegrasyon.WebApplication.Services.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{
    public class CoreMarketplaceTask : IScheduledTask
    {
        private readonly IIntegrationService _integrationService;

        public CoreMarketplaceTask(IIntegrationService integrationService)
        {
            _integrationService = integrationService;
        }
        public Task Invoke()
        {
            _integrationService.Start();

            return Task.CompletedTask;
        }
    }
}
