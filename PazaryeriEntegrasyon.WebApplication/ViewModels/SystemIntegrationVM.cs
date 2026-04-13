using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class SystemIntegrationVM
    {
        public IntegrationInfo CoreMarketplaceInfo { get; set; }

        public IntegrationInfo ImportNewProductsInfo { get; set; }
    }
}
