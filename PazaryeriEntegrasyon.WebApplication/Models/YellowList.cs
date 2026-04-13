using System;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    /// <summary>
    /// Trendyolda fiyat değişikliği yapılıp korgünde güncellenmeyecekler listesini tutar.
    /// </summary>
    public class YellowList:BaseEntity
    {
        public int ProductId { get; set; }
        public int VariantId { get; set; }
        public DateTime AddedDate{ get; set; }
    }
}
