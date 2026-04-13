using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class TaskHistory : BaseEntity
    {
        public TaskType TaskType { get; set; }

        public bool FinishedWithoutErrors { get; set; }

        public DateTime Date { get; set; }

        public string ErrorMessage { get; set; }

        public string ErrorStackTrace { get; set; }
    }
}
