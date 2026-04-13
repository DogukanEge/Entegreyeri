using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Integration
{
    /// <summary>
    /// Yeni ürünleri, kategorileri ve markaları kontrol eder. Yeni gelenleri sisteme ekler.
    /// </summary>
    public interface IProductIntegrationService
    {
        void Start();
    }
}
