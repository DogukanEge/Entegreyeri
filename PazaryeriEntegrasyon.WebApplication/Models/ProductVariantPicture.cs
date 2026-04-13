using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class ProductVariantPicture : BaseEntity
    {
        public string URL { get; set; }

        public ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }

        public int? DisplayOrder { get; set; }
    }
}
