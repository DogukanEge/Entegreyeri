using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IBrandService
    {
        /// <summary>
        /// Kendisine gönderilen brandcolumn değerine göre markaları korgünden çeker ve veri tabanına kaydeder.
        /// </summary>
        /// <param name="brandColumn"></param>
        /// <returns></returns>
        Task InitKorgunBrands(BrandColumn brandColumn);

        /// <summary>
        /// Veritabanın kayıtlı korgün markalarını çeker.
        /// </summary>
        /// <returns></returns>
        List<Brand> GetAllBrands();

        IQueryable<Brand> GetAllBrandsAsIQueryable();

        void InsertBrands(List<Brand> brands);


        /// <summary>
        /// Trendyolda eşleştirmesi yapılmamış markaları çeker
        /// </summary>
        /// <returns></returns>
        IQueryable<Brand> GetNotMappedTrendyolBrands();
    }
}
