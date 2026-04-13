using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IIntegrationInfoService
    {
        void Insert(IntegrationInfo integrationInfo);

        IQueryable<IntegrationInfo> GetIntegrationInfos();

        void Delete(IQueryable<IntegrationInfo> ıntegrationInfos);
    }
}
