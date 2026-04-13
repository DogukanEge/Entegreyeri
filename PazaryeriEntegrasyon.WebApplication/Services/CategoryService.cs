using Korgun;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class CategoryService : ICategoryService
    {
        private IRepository<Category> _categoryRepository;
        private IRepository<Product> _productRepository;
        private IRepository<TrendyolCategoryMapping> _trendyolCategoryMappingRepository;
        private readonly IKorgunService _korgunService;
        private readonly IRepository<HepsiburadaCategoryMapping> _hepsiburadaCategoryMappingRepository;

        public CategoryService(IRepository<Category> categoryRepository,
                               IRepository<TrendyolCategoryMapping> trendyolCategoryMappingRepository,
                               IRepository<Product> productRepository,
                               IKorgunService korgunService,
                               IRepository<HepsiburadaCategoryMapping> hepsiburadaCategoryMappingRepository)
        {
            _categoryRepository = categoryRepository;
            _trendyolCategoryMappingRepository = trendyolCategoryMappingRepository;
            _korgunService = korgunService;
            _productRepository = productRepository;
            _hepsiburadaCategoryMappingRepository = hepsiburadaCategoryMappingRepository;
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepository.Table.ToList();
        }

        public void InsertCategory(Category category)
        {
            _categoryRepository.Insert(category);
        }

        public void InsertCategories(List<Category> categories)
        {
            _categoryRepository.Insert(categories);
        }

        public async Task InitKorgunCategories(CategoryColumn categoryColumn)
        {
            var categories = _korgunService.GetKorgunCategories(categoryColumn, out List<Product> korgunProducts, false);
            _categoryRepository.Insert(categories);
        }



        public Category GetCategoryById(int categoryId)
        {
            return _categoryRepository.GetById(categoryId);
        }


        public IQueryable<Category> GetCategoriesAsIQueryable()
        {
            return _categoryRepository.Table;
        }


        public IQueryable<Category> GetNotMappedTrendyolCategories()
        {
            return _categoryRepository.Table.Where(b => !_trendyolCategoryMappingRepository.Table.Select(map => map.CategoryId).Contains(b.Id));

        }


        public Category GetCategoryByProductId(int productId)
        {
            return _productRepository.Table.Where(o => o.Id == productId).Select(q => q.Category).FirstOrDefault();
        }

        public IQueryable<Category> GetNotMappedCategoriesForHepsiburada()
        {
            return _categoryRepository.Table.Where(b => !_hepsiburadaCategoryMappingRepository.Table.Select(map => map.CategoryId).Contains(b.Id));
        }
    }
}
