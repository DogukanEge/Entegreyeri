using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class OrderItem : BaseEntity
    {
        public virtual ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }

        public int Quantity { get; set; }

        public decimal ItemPrice { get; set; }

        public decimal? ItemDiscount { get; set; }
    }
}
