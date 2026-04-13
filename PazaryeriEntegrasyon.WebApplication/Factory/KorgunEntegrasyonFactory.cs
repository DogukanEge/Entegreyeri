using Korgun;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Factory
{
    public class KorgunEntegrasyonFactory
    {
        private readonly IConfigurationService<KorgunConfiguration> _configurationService;

        public KorgunEntegrasyonFactory(IConfigurationService<KorgunConfiguration> configurationService)
        {
            _configurationService = configurationService;
        }

        public KorgunEntegrasyon Create()
        {
            string wsUrl = "";
            var configuration = _configurationService.GetConfigration();


            if (configuration == null)
                return null;

            if (configuration != null)
                wsUrl = configuration.WebServiceUrl;

            if(configuration.KGWSVersion == Data.Constants.KGWSVersion.V1)
            {
                return new KorgunEntegrasyon(wsUrl, Korgun.Common.Enums.WSVersion.V1);
            }
            else if(configuration.KGWSVersion == Data.Constants.KGWSVersion.V2)
            {
                return new KorgunEntegrasyon(wsUrl, Korgun.Common.Enums.WSVersion.V2);
            }

            if (!string.IsNullOrEmpty(wsUrl))
            {
                return new KorgunEntegrasyon(wsUrl);
            }

            return null;
        }
    }
}
