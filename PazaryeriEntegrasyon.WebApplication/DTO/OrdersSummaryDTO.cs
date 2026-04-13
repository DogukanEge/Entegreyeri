using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class OrdersSummaryForMarketplace
    {
        public OrdersSummaryForMarketplace()
        {
            Orders = new List<OrdersSummaryDTO>();
        }

        public string Marketplace { get; set; }

        public List<OrdersSummaryDTO> Orders { get; set; }
    }

    public class OrdersSummaryDTO
    {
        public string Date { get; set; }

        public int NumberOfOrders { get; set; }
    }
}
