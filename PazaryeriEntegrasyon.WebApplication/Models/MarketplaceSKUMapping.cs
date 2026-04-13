using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class MarketplaceSKUMapping : BaseEntity
    {
        public int Marketplace { get; set; }

        public virtual Product Product { get; set; }

        public int ProductId { get; set; }

        public string SKU { get; set; }
    }
}
