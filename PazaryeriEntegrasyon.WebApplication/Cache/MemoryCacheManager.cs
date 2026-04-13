using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Cache
{
    public class MemoryCacheManaer : IMemoryCacheManager
    {
        private readonly IMemoryCache _memoryCache;

        public MemoryCacheManaer(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public T Get<T>(string cacheKey)
        {
            if (string.IsNullOrWhiteSpace(cacheKey))
                throw new ArgumentException("Empty cache key while getting the cached object");

            if (!_memoryCache.TryGetValue(cacheKey, out T obj))
                return default(T);

            return obj;
        }

        public void Remove(string cacheKey)
        {
            if (string.IsNullOrWhiteSpace(cacheKey))
                throw new ArgumentException("Empty cache key while removing the cached object");

            _memoryCache.Remove(cacheKey);
            return;

        }

        public void Set(object obj, string cacheKey, int? cacheTimeInMinutes = 60)
        {
            if (obj == null)
                throw new ArgumentNullException();

            if (string.IsNullOrWhiteSpace(cacheKey))
                throw new ArgumentException("Empty cache key while setting the cached object");

            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes((int)cacheTimeInMinutes)
            };

            _memoryCache.Set(cacheKey, obj, options);
        }
    }
}
