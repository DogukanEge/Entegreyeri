using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IMarketplaceGeneralMappingService
    {
        void Insert(MarketplaceGeneralMapping entity);

        void RemoveById(int id);

        bool GeneralMappingExists(Marketplace marketplace, int categoryId, string attributeId, string xkod, string ykod);

        IQueryable<MarketplaceGeneralMapping> GetMarketplaceGeneralMappings(Marketplace marketplace);
    }
}
