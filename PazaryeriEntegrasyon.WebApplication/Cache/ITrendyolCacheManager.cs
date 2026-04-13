using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Cache
{
    /// <summary>
    /// In-Memory Cache
    /// 24 Saatte 1 yenilenir.
    /// </summary>
    public interface ITrendyolCacheManager
    {
        CategoryTreeDTO GetCategoryTreeDTO();

        CategoryDTO GetCategoryAttbributes(long trendyolCategoryId);

    }
}
