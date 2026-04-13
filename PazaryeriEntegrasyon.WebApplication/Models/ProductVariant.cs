using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class ProductVariant : BaseEntity
    {
        /// <summary>
        /// Urun açıklaması(HTML olarak kullanılacak)
        /// </summary>
        public string Description { get; set; }

        public string YKod { get; set; }

        public string YTanim { get; set; }

        public string XKod { get; set; }

        public string XTanim { get; set; }

        public string Barcode { get; set; }

        public int StockQuantity { get; set; }

        public string OzKod1 { get; set; }

        public string OzKod2 { get; set; }

        public string OzKod3 { get; set; }

        public string OzKod4 { get; set; }

        public string OzKod5 { get; set; }

        public string OzKod6 { get; set; }

        public string OzKod7 { get; set; }

        public string OzKod8 { get; set; }

        public string OzKod9 { get; set; }

        public string OzKod10 { get; set; }

        public string OzKod11 { get; set; }

        public string OzKod12 { get; set; }

        public string OzKod13 { get; set; }

        public string OzKod14 { get; set; }

        public string OzKod15 { get; set; }

        public string OzKod16 { get; set; }

        public string OzKod17 { get; set; }

        public string OzKod18 { get; set; }

        public string OzKod19 { get; set; }

        public string OzKod20 { get; set; }

        public double Price { get; set; }

        public double? Price2 { get; set; }

        public double? Price3 { get; set; }

        public virtual Product ParentProduct { get; set; }

        public int ParentProductId { get; set; }

        /// <summary>
        /// enum ProductType
        /// </summary>
        public int ProductType { get; set; }

        public string GeneratedName { get; set; }

        public int? GeneratedPieceCount { get; set; }

        public virtual ProductVariant DerivedFromVariant { get; set; }

        public int? DerivedFromVariantId { get; set; }

        public virtual ICollection<ProductVariant> GeneratedProductVariants { get; set; }

        /// <summary>
        /// Reverse navigation prop
        /// </summary>
        public virtual ICollection<TrendyolAttributeMapping> TrendyolAttributeMappings { get; set; }

        /// <summary>
        /// Reverse navigation prop
        /// </summary>
        public virtual ICollection<HepsiburadaAttributeMapping> HepsiburadaAttributeMapings { get; set; }

        public virtual ICollection<ProductVariantPicture> ProductPictures { get; set; }

        public virtual ICollection<MarketplaceProductPrice> MarketplaceProductPrices { get; set; }

        public virtual ProductVariantBarcodeMapping ProductVariantBarcodeMapping { get; set; }

    }
}
