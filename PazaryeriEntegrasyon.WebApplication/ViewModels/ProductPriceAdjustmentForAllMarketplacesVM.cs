using DocumentFormat.OpenXml.Drawing.Diagrams;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class ProductPriceAdjustmentForAllMarketplacesVM
    {

        public ProductPriceAdjustmentForAllMarketplacesVM()
        {
            Marketplaces = new List<Marketplace>();
        }


        [Display(Description = "Muhasebeden gelen fiyatı yüzdelik olarak arttırır.")]
        public int? AdjustmentPercentage { get; set; }

        [Display(Description = "Ürünün satışa açılacağı fiyattır.")]
        public double? SalePrice { get; set; }

        [Display(Description = "Ürünün liste fiyatıdır. Üstü çizili olarak gösterilir, satış fiyatı değildir.")]
        public double? ListPrice { get; set; }

        [Display(Description = "Fiyatlandırmanın yapılacağı ")]
        public List<Marketplace> Marketplaces { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }

    }
}
