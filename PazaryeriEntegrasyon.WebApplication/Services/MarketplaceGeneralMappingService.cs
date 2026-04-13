using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class MarketplaceGeneralMappingService : IMarketplaceGeneralMappingService
    {
        private readonly IRepository<MarketplaceGeneralMapping> _mappingRepository;

        public MarketplaceGeneralMappingService(IRepository<MarketplaceGeneralMapping> mappingRepository)
        {
            _mappingRepository = mappingRepository;
        }

        public bool GeneralMappingExists(Marketplace marketplace, int categoryId, string attributeId, string xkod, string ykod)
        {
            if (string.IsNullOrWhiteSpace(attributeId))
                throw new ArgumentNullException();

            return _mappingRepository.TableNoTracking.Where(o => o.Marketplace == marketplace && o.CategoryId == categoryId && o.AttributeId == attributeId && o.XKod == xkod && o.YKod == ykod).Any();
        }

        public IQueryable<MarketplaceGeneralMapping> GetMarketplaceGeneralMappings(Marketplace marketplace)
        {
            return _mappingRepository.TableNoTracking.Where(o => o.Marketplace == marketplace);
        }

        public void Insert(MarketplaceGeneralMapping entity)
        {
            if (entity == null)
                throw new ArgumentNullException();

            _mappingRepository.Insert(entity);
        }

        public void RemoveById(int id)
        {
            var entity = _mappingRepository.Table.Where(o => o.Id == id).Single();
            _mappingRepository.Delete(entity);
        }
    }
}
