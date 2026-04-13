using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class TrendyolCategoryMapping : BaseEntity
    {
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        public long TrendyolCategoryId { get; set; }
        public string TrendyolCategoryName { get; set; }
    }
}
