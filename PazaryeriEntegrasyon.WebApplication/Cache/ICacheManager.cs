using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Cache
{
    public interface ICacheManager
    {
        T Get<T>(string cacheKey);

        void Set(object obj, string cacheKey, int? cacheTimeInMinutes = 60);

        void Remove(string cacheKey);
    }
}
