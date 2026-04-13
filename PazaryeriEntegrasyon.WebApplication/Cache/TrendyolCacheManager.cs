using Microsoft.Extensions.Caching.Memory;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Cache
{
    public class TrendyolCacheManager : ITrendyolCacheManager
    {
        private readonly ITrendyolCategoryService _trendyolCategoryService;
        private readonly IMemoryCache _memoryCache;

        public TrendyolCacheManager(ITrendyolCategoryService trendyolCategoryService,
                                    IMemoryCache memoryCache)
        {
            _trendyolCategoryService = trendyolCategoryService;
            _memoryCache = memoryCache;
        }

        public CategoryDTO GetCategoryAttbributes(long trendyolCategoryId)
        {
            var exists = _memoryCache.TryGetValue($"trendyolCategoryDTO-{trendyolCategoryId}", out CategoryDTO trendyolCategoryDTO);
            if (exists)
                return trendyolCategoryDTO;
            else
            {
                InsertCategoryDTO(trendyolCategoryId);
                var exists2 = _memoryCache.TryGetValue($"trendyolCategoryDTO-{trendyolCategoryId}", out CategoryDTO trendyolCategoryDTO2);
                if (exists2)
                    return trendyolCategoryDTO2;
            }
            return null;
        }

        private void InsertCategoryDTO(long trendyolCategoryId)
        {
            if (!_memoryCache.TryGetValue($"trendyolCategoryDTO-{trendyolCategoryId}", out CategoryDTO trendyolCategoryDTO))
            {
                //Burada cache için belirli ayarlamaları yapıyoruz.Cache süresi,önem derecesi gibi
                var cacheExpOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = DateTime.Now.AddDays(1),
                    Priority = CacheItemPriority.Normal
                };

                var categoryDTO = _trendyolCategoryService.GetCategoryAttributes(trendyolCategoryId);
                //Bu satırda belirlediğimiz key'e göre ve ayarladığımız cache özelliklerine göre kategorilerimizi in-memory olarak cache'liyoruz.
                _memoryCache.Set($"trendyolCategoryDTO-{trendyolCategoryId}", categoryDTO, cacheExpOptions);
            }

        }

        public CategoryTreeDTO GetCategoryTreeDTO()
        {
            var exists = _memoryCache.TryGetValue("trendyolCategoryTreeDTO", out CategoryTreeDTO trendyolCategoryTreeDTO);
            if (exists)
                return trendyolCategoryTreeDTO;
            else
            {
                InsertCategoryTree();
                var exists2 = _memoryCache.TryGetValue("trendyolCategoryTreeDTO", out CategoryTreeDTO trendyolCategoryTreeDTO2);
                if (exists2)
                    return trendyolCategoryTreeDTO2;
            }
            return null;
        }


        private void InsertCategoryTree()
        {
            if (!_memoryCache.TryGetValue("trendyolCategoryTreeDTO", out CategoryTreeDTO trendyolCategoryTreeDTO))
            {
                //Burada cache için belirli ayarlamaları yapıyoruz.Cache süresi,önem derecesi gibi
                var cacheExpOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = DateTime.Now.AddDays(1),
                    Priority = CacheItemPriority.Normal
                };

                var categoryTreeDTO = _trendyolCategoryService.GetAllCategories();
                //Bu satırda belirlediğimiz key'e göre ve ayarladığımız cache özelliklerine göre kategorilerimizi in-memory olarak cache'liyoruz.
                _memoryCache.Set("trendyolCategoryTreeDTO", categoryTreeDTO, cacheExpOptions);
            }
        }
    }
}
