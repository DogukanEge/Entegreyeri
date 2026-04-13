using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class IntegrationConfiguration : BaseConfiguration
    {
        public bool IsTrendyolActive { get; set; }

        public bool IsHepsiburadaActive { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
