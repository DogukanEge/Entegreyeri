using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IMarketplaceSKUService
    {
        MarketplaceSKUMapping GetMarketplaceSKU(Marketplace marketplace, int productId);

        void Insert(MarketplaceSKUMapping marketplaceSKUMapping);

        Product GetProductFromSKU(string marketplaceSKU, Marketplace marketplace);
    }
}
