using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Api;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolCategoryService : ITrendyolCategoryService
    {
        private IProductCategoryControllerApi _productCategoryControllerApi;
        private readonly TrendyolHelper _trendyolHelper;

        public TrendyolCategoryService(IProductCategoryControllerApi productCategoryControllerApi, TrendyolHelper trendyolHelper)
        {
            _productCategoryControllerApi = productCategoryControllerApi;
            _trendyolHelper = trendyolHelper;

            _trendyolHelper.SetUserAgent(_productCategoryControllerApi);
        }

        public CategoryTreeDTO GetAllCategories() 
        {
            return _productCategoryControllerApi.GetCategoryTreeUsingGET();
        }

        public List<CategoryDTO> GetCategoryAttributes(IEnumerable<long> categoryIds)
        {
            if (categoryIds == null)
                throw new ArgumentNullException(nameof(categoryIds));

            if (categoryIds.Count() == 0)
                return new List<CategoryDTO>();

            List<CategoryDTO> categoryDTOs = new List<CategoryDTO>();

            foreach(long categoryId in categoryIds)
            {
                categoryDTOs.Add(_productCategoryControllerApi.GetCategoryAttributesUsingGET(categoryId));
            }

            return categoryDTOs;
        }

        public CategoryDTO GetCategoryAttributes(long categoryId)
        {
            return _productCategoryControllerApi.GetCategoryAttributesUsingGET(categoryId);
            
        }
    }
}
