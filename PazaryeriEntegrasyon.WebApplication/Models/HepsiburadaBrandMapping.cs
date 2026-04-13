using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class HepsiburadaBrandMapping : BaseEntity
    {
        public Brand Brand { get; set; }

        public int BrandId { get; set; }

        [Required]
        public string HepsiburadaBrandName { get; set; }

    }
}
