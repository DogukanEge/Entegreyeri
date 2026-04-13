using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Korgun
{
    public interface IKorgunIntegrationService
    {
        /// <summary>
        /// Muhasebeye aktarılmamış pazaryeri siparişlerini içeriye aktarır.
        /// </summary>
        RunTimeInfo ProcessOrders();

        /// <summary>
        /// Ürün güncellemelerini içeri aktarır.
        /// Ürün pazaryerinde satışta ise ürünleri update kuyruğuna alır
        /// </summary>
        RunTimeInfo FetchAndProcessProductUpdates(out RunTimeInfo processUpdatesForUpdateQueue);

        /// <summary>
        /// Ürün güncellemelerini içeri aktarır.
        /// Ürün pazaryerinde satışta ise ürünleri update kuyruğuna alır
        /// </summary>
        RunTimeInfo ProcessProductUpdates(out RunTimeInfo processUpdatesForUpdateQueue);

    }
}
