using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Api;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolShippingService : ITrendyolShippingService
    {
        private readonly IShipmentProviderControllerApi _shipmentProviderControllerApi;
        private readonly TrendyolHelper _trendyolHelper;

        public TrendyolShippingService(IShipmentProviderControllerApi shipmentProviderControllerApi,
                                       TrendyolHelper trendyolHelper)
        {
            _shipmentProviderControllerApi = shipmentProviderControllerApi;
            _trendyolHelper = trendyolHelper;

            _trendyolHelper.SetUserAgent(_shipmentProviderControllerApi);
        }


        public List<ShipmentProvider> GetShipmentProviders()
        {
            return _shipmentProviderControllerApi.ProvidersUsingGET();
        }
    }
}
