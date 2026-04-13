using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public interface ITrendyolBrandService
    {
        /// <summary>
        /// İsimden arama yaparak markaları döndürür.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        List<Brand> GetBrandsByName(string name);

        /// <summary>
        /// Sayfalanmış olarak markaları döndürür.
        /// </summary>
        /// <param name="page">Sayfa numarası</param>
        /// <param name="pageSize">Sayfada bulunan marka sayısı</param>
        /// <returns></returns>
        List<Brand> GetPagedBrands(int? page = null, int? pageSize = null);
    }
}
