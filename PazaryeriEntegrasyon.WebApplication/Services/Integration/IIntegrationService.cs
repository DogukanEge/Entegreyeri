using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Integration
{
    /// <summary>
    /// Genel entegrasyon.
    /// Stok ve fiyatların sistem üzerinden güncellenmesi.
    /// Pazaryerleri için ürün açma ve güncelleme, siparişlerin içeri aktarılması.
    /// </summary>
    public interface IIntegrationService
    {
        /// <summary>
        /// Entegrasyonu başlatır.
        /// </summary>
        void Start();
    }
}
