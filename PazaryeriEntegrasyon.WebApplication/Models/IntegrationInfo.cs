using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    /// <summary>
    /// Entegrasyon çalışma zamanları vs tutulacak.
    /// </summary>
    public class IntegrationInfo : BaseEntity
    {
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        /// <summary>
        /// Catch edilmemiş exceptionlar için kullanılır.
        /// </summary>
        public bool CompletedWihoutExceptions { get; set; }

        public string ErrorMsg { get; set; }

        public string ErrorStackTrace { get; set; }

        public TimeSpan RunTimeSpan { get; set; }

        public string AdminComment { get; set; }

        /// <summary>
        /// enum Data.Constants.IntegrationType
        /// </summary>
        public int IntegrationType { get; set; }

        public virtual List<RunTimeInfo> RunTimeInfos { get; set; }

        /// <summary>
        /// RunTime'lar içerisinde hatanın olup olmadığını belirtmek için kullanılır.
        /// </summary>
        public bool CompletedWithoutErrors { get; set; }
    }
}
