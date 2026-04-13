using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class ProductBasedCategoryMapping : BaseEntity
    {
        public int Marketplace { get; set; }

        public virtual Product Product { get; set; }

        public int ProductId { get; set; }

        public long MarketplaceCategoryId { get; set; }

        public string MarketplaceCategoryName { get; set; }
    }
}
