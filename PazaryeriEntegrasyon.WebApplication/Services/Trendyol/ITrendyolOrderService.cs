using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public interface ITrendyolOrderService
    {
        ShipmentPackageResponse GetOrders(TrendyolGetOrderParams trendyolGetOrderParams);
    }
}
