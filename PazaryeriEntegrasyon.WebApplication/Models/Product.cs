using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class Product : BaseEntity
    {
        /// <summary>
        /// Korgün: UrunKodu
        /// Trendyol: ProductMainId
        /// </summary>
        /// 
        public string SKU { get; set; }

        public string Name { get; set; }

        public string CurrencyType { get; set; }

        public int VatRate { get; set; }

        public Category Category { get; set; }

        public int CategoryId { get; set; }

        public Brand KorgunBrand { get; set; }

        public int KorgunBrandId { get; set; }

        /// <summary>
        /// birim
        /// </summary>
        public string Unit { get; set; }

        public virtual ICollection<ProductVariant> ProductVariants { get; set; }

        public virtual ICollection<ProductBasedCategoryMapping> ProductBasedCategoryMappings { get; set; }
    }
}
