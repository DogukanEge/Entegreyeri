using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    /// <summary>
    /// Periyodik işlemler için değerlerin tutulduğu tablo
    /// </summary>
    public class RunTimeInfo : BaseEntity
    {
        public virtual IntegrationInfo IntegrationInfo { get; set; }

        public int IntegrationInfoId { get; set; }

        public DateTime RunTimeDate { get; set; }

        /// <summary>
        /// Data.Constants -> (enum) OperationType
        /// </summary>
        public int Operation { get; set; }

        /// <summary>
        /// Data.Constants -> (enum) Platform
        /// </summary>
        public int CheckedSystem { get; set; }

        /// <summary>
        /// Saniye cinsinden çalışma süresi
        /// </summary>
        public TimeSpan RunTime { get; set; }

        /// <summary>
        /// Mesaj için kullanılır.
        /// </summary>
        public string AdminComment { get; set; }

        /// <summary>
        /// İşlem sırasında hata oluşup oluşmadığını belirtir
        /// </summary>
        public bool FinishedWithoutExceptions { get; set; }
    }
}
