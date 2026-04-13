using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public interface IHepsiburadaIntegrationService
    {
        /// <summary>
        /// Ürün açma workflowunu gerçekleştirir
        /// </summary>
        RunTimeInfo PublishProducts();

        RunTimeInfo ProcessProductUpdates();

        RunTimeInfo CheckProductCreateResults();

        RunTimeInfo CheckProductUpdateResults();

        RunTimeInfo CheckProductStatusesForActivating();

        /// <summary>
        /// Hepsiburadadan yeni siparişleri çeker ve sisteme kaydeder
        /// </summary>
        RunTimeInfo GetOrders();

        RunTimeInfo ImportOrders(DateTime beginDate, DateTime endDate);

        RunTimeInfo ImportShippedOrders(DateTime beginDate, DateTime endDate);

        RunTimeInfo ImportOrdersByOrderNumbers(List<string> orderNumbers);

        void Start();
    }
}
