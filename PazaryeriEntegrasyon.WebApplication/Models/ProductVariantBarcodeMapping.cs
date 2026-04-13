using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class ProductVariantBarcodeMapping : BaseEntity
    {
        public virtual ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }

        public string Barcode { get; set; }
    }
}
