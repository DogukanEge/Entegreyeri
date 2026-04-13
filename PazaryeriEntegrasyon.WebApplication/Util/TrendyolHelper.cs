using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Client;

namespace PazaryeriEntegrasyon.WebApplication.Util
{
    public class TrendyolHelper
    {
        private readonly TrendyolConfiguration _trendyolConfiguration;

        public TrendyolHelper(IConfigurationService<TrendyolConfiguration> trendyolConfigurationService)
        {
            _trendyolConfiguration = trendyolConfigurationService.GetConfigration();
        }

        public void SetUserAgent(IApiAccessor apiAccessor)
        {
            if (apiAccessor == null)
                throw new ArgumentNullException();

            if (_trendyolConfiguration == null)
                return;

            apiAccessor.Configuration.UserAgent = $"{_trendyolConfiguration.SupplierId} - {TrendyolDefaults.IntegrationCompanyName}";

            if (!string.IsNullOrWhiteSpace(_trendyolConfiguration.StoreFrontCode))
            {
                apiAccessor.Configuration.AddDefaultHeader("storeFrontCode", _trendyolConfiguration.StoreFrontCode.Trim());
            }
        }
    }
}
