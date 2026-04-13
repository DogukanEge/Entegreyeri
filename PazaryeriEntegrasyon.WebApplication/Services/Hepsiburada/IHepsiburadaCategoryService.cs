using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HBClient;
using HBClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public interface IHepsiburadaCategoryService
    {
        /// <summary>
        /// Hepsiburadada bulunan bütün kategorileri döndürür.
        /// </summary>
        /// <returns></returns>
        List<CategoryDTO> GetAllCategories();

        /// <summary>
        /// Kategoriye ait özellikleri çeker.
        /// </summary>
        /// <param name="categoryId">Hepsiburada Kategori ID</param>
        /// <returns></returns>
        CategoryAttributes GetCategoryAttributes(long categoryId);

        /// <summary>
        /// Değerleri fix olan attributelar için alabilecekleri değerleri döndürür.
        /// </summary>
        /// <param name="categoryId">Hepsiburada Kategori ID</param>
        /// <param name="attributeId">Özellik ID</param>
        /// <returns></returns>
        CategoryAttributeValues GetAttributeValues(long categoryId, string attributeId);

    }
}
