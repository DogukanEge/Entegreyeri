using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public interface IHepsiburadaOrderService
    {
        List<Order> GetOrdersFromHepsiburada(DateTime? beginDate = null, DateTime? endDate = null);

        List<Order> GetShippedOrdersFromHepsiburada(DateTime? beginDate = null, DateTime? endDate = null);

        List<Order> GetOrdersFromHepsiburadaByOrderNumbers(List<string> orderNumbers);
    }
}
