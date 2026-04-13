using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface ICategoryService
    {
        /// <summary>
        /// Bütün kategorileri döndürür.
        /// </summary>
        /// <returns></returns>
        List<Category> GetAllCategories();

        void InsertCategory(Category category);

        void InsertCategories(List<Category> categories);

        /// <summary>
        /// Kendisine gönderilen categorycolumn değerine göre kategorileri korgünden çekerek veri tabanına kaydeder.
        /// </summary>
        /// <param name="categoryColumn"></param>
        /// <returns></returns>
        Task InitKorgunCategories(CategoryColumn categoryColumn);

        /// <summary>
        /// Verilen CategoryID değerine göre kategori çeker.
        /// </summary>
        /// <param name="id">Category ID</param>
        /// <returns></returns>
        Category GetCategoryById(int categoryId);

        /// <summary>
        /// IQueryable olarak bütün tabloyu döndürür
        /// </summary>
        IQueryable<Category> GetCategoriesAsIQueryable();

        /// <summary>
        /// Ürüne ait kategoriyi döndürür.
        /// </summary>
        /// <param name="productId">Product ID</param>
        /// <returns></returns>
        Category GetCategoryByProductId(int productId);


        /// <summary>
        /// Trendyolda eşleştirmesi yapılmamış olan kategorileri IQueryable olarak döndürür.
        /// </summary>
        /// <returns></returns>
        IQueryable<Category> GetNotMappedTrendyolCategories();

        IQueryable<Category> GetNotMappedCategoriesForHepsiburada();
    }
}
