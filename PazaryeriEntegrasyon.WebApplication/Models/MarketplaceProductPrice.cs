using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class MarketplaceProductPrice : BaseEntity
    {
        [Display( Description ="Muhasebeden gelen fiyatı yüzdelik olarak arttırır.")]
        public int? AdjustmentPercentage { get; set; }

        [Display(Description = "Ürünün satışa açılacağı fiyattır.")]
        public double? SalePrice { get; set; }

        [Display(Description = "Ürünün liste fiyatıdır. Üstü çizili olarak gösterilir, satış fiyatı değildir.")]
        public double? ListPrice { get; set; }

        public int Marketplace { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }

        public int ProductVariantId { get; set; }
    }
}
