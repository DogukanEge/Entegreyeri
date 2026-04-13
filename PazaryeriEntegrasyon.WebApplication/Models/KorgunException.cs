using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class KorgunException : BaseEntity
    {
        public string ErrorMessage { get; set; }

        public string ErrorCode { get; set; }

        public DateTime Date { get; set; }

        public string Action { get; set; }

        public string ErrorStackTrace { get; set; }
    }
}
