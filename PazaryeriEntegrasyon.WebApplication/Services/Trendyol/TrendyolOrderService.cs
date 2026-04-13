using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Api;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolOrderService : ITrendyolOrderService
    {
        #region Fields
        private readonly IShipmentPackageControllerApi _shipmentPackageControllerApi;
        private readonly TrendyolHelper _trendyolHelper;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        #endregion

        #region Ctor
        public TrendyolOrderService(IShipmentPackageControllerApi shipmentPackageControllerApi,
                                    IConfigurationService<TrendyolConfiguration> trendyolConfiguraitonService,
                                    TrendyolHelper trendyolHelper)
        {
            _shipmentPackageControllerApi = shipmentPackageControllerApi;
            _trendyolConfigurationService = trendyolConfiguraitonService;
            _trendyolHelper = trendyolHelper;
            SetBesicAuth();
            trendyolHelper.SetUserAgent(_shipmentPackageControllerApi);
        }
        #endregion

        #region Private Methods
        private void SetBesicAuth()
        {
            var config = _trendyolConfigurationService.GetConfigration();
            if(config != null)
            {
                _shipmentPackageControllerApi.Configuration.Password = config.APIPassword;
                _shipmentPackageControllerApi.Configuration.Username = config.APIUsername;
            }
        }

        private static (DateTime? StartDate, DateTime? EndDate) NormalizeDateRange(DateTime? startDate, DateTime? endDate)
        {
            if (startDate == null && endDate == null)
            {
                return (null, null);
            }

            var effectiveEndDate = endDate ?? DateTime.Now;
            var effectiveStartDate = startDate;
            var maxLookbackStart = effectiveEndDate.AddDays(-14);

            if (effectiveStartDate == null || effectiveStartDate < maxLookbackStart)
            {
                effectiveStartDate = maxLookbackStart;
            }

            if (effectiveStartDate > effectiveEndDate)
            {
                effectiveStartDate = effectiveEndDate;
            }

            return (effectiveStartDate, effectiveEndDate);
        }

        #endregion

        #region Methods
        public ShipmentPackageResponse GetOrders(TrendyolGetOrderParams trendyolGetOrderParams)
        {
            var config = _trendyolConfigurationService.GetConfigration();

            string orderByField = null;
            if(trendyolGetOrderParams.OrderByField > 0)
            {
                orderByField = trendyolGetOrderParams.OrderByField.ToString();
            }

            string orderByDirection = null;
            if(trendyolGetOrderParams.OrderByDirection > 0)
            {
                orderByDirection = trendyolGetOrderParams.OrderByDirection.ToString();
            }

            var (normalizedStartDate, normalizedEndDate) = NormalizeDateRange(
                trendyolGetOrderParams.StartDate,
                trendyolGetOrderParams.EndDate);

            long? endDateStamp = null;
            if(normalizedEndDate != null)
            {
                endDateStamp = Convert.ToDateTime(normalizedEndDate).ToUnixTime();
            }

            long? startDateStamp = null;
            if (normalizedStartDate != null)
            {
                startDateStamp = Convert.ToDateTime(normalizedStartDate).ToUnixTime();
            }

            List<string> statusList = null;
            if (trendyolGetOrderParams.StatusList != null && trendyolGetOrderParams.StatusList.Count > 0)
            {
                statusList = trendyolGetOrderParams.StatusList;
            }


            var orders = _shipmentPackageControllerApi.OrdersUsingGET(supplierId: config.SupplierId,
                orderByDirection: orderByDirection, orderByField: orderByField, page: trendyolGetOrderParams.Page,
                size: trendyolGetOrderParams.Size, status: statusList, endDate: endDateStamp, startDate: startDateStamp,
                orderNumber: trendyolGetOrderParams.OrderNumber);

            return orders;
        }
        #endregion


    }
}
