using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class IntegrationInfoService : IIntegrationInfoService
    {
        private readonly IRepository<IntegrationInfo> _integrationInfoRepository;

        public IntegrationInfoService(IRepository<IntegrationInfo> integrationInfoRepository)
        {
            _integrationInfoRepository = integrationInfoRepository;
        }

        public void Delete(IQueryable<IntegrationInfo> ıntegrationInfos)
        {
            _integrationInfoRepository.Delete(ıntegrationInfos);
        }

        public IQueryable<IntegrationInfo> GetIntegrationInfos()
        {
            return _integrationInfoRepository.Table;
        }

        public void Insert(IntegrationInfo integrationInfo)
        {
            _integrationInfoRepository.Insert(integrationInfo);
        }
    }
}
