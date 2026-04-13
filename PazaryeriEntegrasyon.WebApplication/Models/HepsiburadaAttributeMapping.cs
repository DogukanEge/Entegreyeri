using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class HepsiburadaAttributeMapping : BaseEntity
    {
        public virtual ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }

        public string HBAttributeId { get; set; }

        public string HBAttributeName { get; set; }

        public string HBAttributeValueName { get; set; }

        public string CustomValue { get; set; }

    }
}
