using Korgun;
using System;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System.Collections.Generic;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.Models;
using Korgun.Model;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using System.Threading.Tasks;
using System.Linq;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class BrandService : IBrandService
    {
        private IRepository<Models.Brand> _brandRepository;
        private IRepository<TrendyolBrandMapping> _trendyolBrandMappingRepository;
        private readonly IKorgunService _korgunService;

        public BrandService(IRepository<Models.Brand> brandRepository, 
                            IKorgunService korgunService,
                            IRepository<TrendyolBrandMapping> trendyolBrandMappingRepository)
        {
            _brandRepository = brandRepository;
            _korgunService = korgunService;
            _trendyolBrandMappingRepository = trendyolBrandMappingRepository;
        }

        public List<Models.Brand> GetAllBrands()
        {
            return _brandRepository.Table.ToList();
        }

        public IQueryable<Models.Brand> GetAllBrandsAsIQueryable()
        {
            return _brandRepository.Table;
        }

        public IQueryable<Models.Brand> GetNotMappedTrendyolBrands()
        {
            return _brandRepository.Table.Where(b => !_trendyolBrandMappingRepository.Table.Select(map => map.KorgunBrandId).Contains(b.Id));
        }

        public async Task InitKorgunBrands(BrandColumn brandColumn)
        {
            var brands = _korgunService.GetKorgunBrands(brandColumn);
            _brandRepository.Insert(brands.Distinct());         
        }

        public void InsertBrands(List<Brand> brands)
        {
            _brandRepository.Insert(brands);
        }
    }
}
