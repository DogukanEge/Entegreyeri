using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class APIError : BaseEntity
    {
        public string ErrorMessage { get; set; }

        public string ErrorCode { get; set; }

        public DateTime Date { get; set; }

        /// <summary>
        ///  enum Marketplace
        /// </summary>
        public int Source { get; set; }
    }
}
