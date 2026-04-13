using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Api;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    /// <summary>
    /// Trendyol Kategori işlemlerini gerçekleştirir.
    /// </summary>
    public interface ITrendyolCategoryService
    {
        /// <summary>
        /// Trendyolda tanımlı bütün kategorileri çeker.
        /// </summary>
        /// <returns></returns>
        CategoryTreeDTO GetAllCategories();

        /// <summary>
        /// Trendyolda tanımlı kategori attributesları çeker.
        /// </summary>
        /// <param name="categoryIds">TrendyolCateogryId leri</param>
        /// <returns></returns>
        List<CategoryDTO> GetCategoryAttributes(IEnumerable<long> categoryIds);


        /// <summary>
        /// Kategoriye ait attributeları döndürür.
        /// </summary>
        /// <param name="categoryId">Trendyol Kategori Id</param>
        /// <returns></returns>
        CategoryDTO GetCategoryAttributes(long categoryId);

    }
}
