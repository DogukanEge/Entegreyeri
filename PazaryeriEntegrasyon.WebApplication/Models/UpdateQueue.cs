using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    /// <summary>
    /// Fiyatı veya stok miktarı güncellenmiş olan ürünleri tutar
    /// </summary>
    public class UpdateQueue : BaseEntity
    {
        public Product Product { get; set; }

        public int ProductId { get; set; }

        public ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }

        public int Marketplace { get; set; }
    }
}
