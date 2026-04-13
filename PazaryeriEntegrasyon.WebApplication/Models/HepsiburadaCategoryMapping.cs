using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class HepsiburadaCategoryMapping : BaseEntity
    {
        public Category Category { get; set; }

        public int CategoryId { get; set; }

        public long HBCategoryId { get; set; }

        public string HBCategoryName { get; set; }

    }
}
