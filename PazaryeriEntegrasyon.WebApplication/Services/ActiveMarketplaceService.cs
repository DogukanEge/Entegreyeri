using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class ActiveMarketplaceService : IActiveMarketplaceService
    {
        private readonly IRepository<IntegrationConfiguration> _integrationConfigRepository;

        public ActiveMarketplaceService(IRepository<IntegrationConfiguration> integrationConfigRepository)
        {
            _integrationConfigRepository = integrationConfigRepository;
        }

        public bool HepsiburadaActive()
        {
            var integrationConfig =  _integrationConfigRepository.TableNoTracking.FirstOrDefault();
            if (integrationConfig == null)
                return false;

            return integrationConfig.IsHepsiburadaActive;
        }

        public bool TrendyolActive()
        {
            var integrationConfig = _integrationConfigRepository.TableNoTracking.FirstOrDefault();
            if (integrationConfig == null)
                return false;

            return integrationConfig.IsTrendyolActive;
        }
    }
}
