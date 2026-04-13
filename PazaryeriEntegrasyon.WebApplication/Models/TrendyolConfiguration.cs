
using System.ComponentModel.DataAnnotations;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class TrendyolConfiguration : BaseConfiguration
    {
        [Required(ErrorMessage = "API Username boş bırakılamaz.")]
        [Display(Name = "API Username")]
        [MaxLength(100)]
        public string APIUsername { get; set; }

        [Required(ErrorMessage = "API Password boş bırakılamaz.")]
        [Display(Name = "API Password")]
        [MaxLength(100)]
        public string APIPassword { get; set; }

        [Required(ErrorMessage = "Satıcı ID boş bırakılamaz.")]
        [Display(Name = "Satıcı ID")]
        public long SupplierId { get; set; }

        [Display(Name = "Store Front Code")]
        [MaxLength(100)]
        public string StoreFrontCode { get; set; }

        [Required(ErrorMessage = "Karar sütunu boş bırakılamaz.")]
        [Display(Name = "Aktfilik Sütunu")]

        public Data.Constants.KorgunOzelKod ActivityColumn { get; set; }

        [Required(ErrorMessage = "Aktiflik değeri boş bırakılamaz.")]
        [Display(Name = "Aktiflik Değeri")]
        [MaxLength(25)]
        public string  ActivityValue {get; set;}

        [Display(Name = "Tüm ürünler için fiyat ayarla")]
        public int? PriceAdjustmentPercentage { get; set; }

        [Required(ErrorMessage = "Kargo firması seçmediniz.")]
        [Display(Name = "Kargo Firması")]
        public int ShippingProviderId { get; set; }

        public string ShippingProvider { get; set; }

        public bool StartIntegration { get; set; }

        [Display(Name = "Ürün Akışını Aktifleştir")]
        public bool ProductIntegration { get; set; }

        [Required(ErrorMessage = "Korgun Personel kod boş bırakılamaz")]
        [Display(Name = "Personel Kod")]
        public string PersonelKod { get; set; }

        [Required(ErrorMessage = "Korgun Satıcı kodu boş bırakılamaz")]
        [Display(Name = "Satıcı Kodu")]
        public string SaticiKod { get; set; }

        [Required(ErrorMessage = "Korgun Kasa boş bırakılamaz")]
        [Display(Name = "Kasa")]
        public string KasaName { get; set; }

        [Required(ErrorMessage = "Korgun Ödeme tipi boş bırakılamaz")]
        [Display(Name = "Ödeme Tipi")]
        public string OdemeTipi { get; set; }

        [Required(ErrorMessage = "Stok Kodu Ön Eki zorunludur")]
        [Display(Name = "Stok Kodu Ön Eki Aktif")]
        public bool EnablePreFix { get; set; }

        [Display(Name = "Stok Kodu Ön Eki")]
        [MaxLength(3, ErrorMessage = "Stok Kodu ön eki 3 karakteri geçemez")]
        public string Prefix { get; set; }

        [Required(ErrorMessage = "Model Kodu Ön Eki zorunludur")]
        [Display(Name = "Model Kodu Ön Eki Aktif")]
        public bool EnableModelCodePrefix { get; set; }

        [Display(Name = "Model Kodu Ön Eki")]
        [MaxLength(3, ErrorMessage = "Model Kodu ön eki 3 karakteri geçemez")]
        public string ModelCodePrefix { get; set; }


    }
}
