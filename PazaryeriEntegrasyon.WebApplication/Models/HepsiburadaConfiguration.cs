using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class HepsiburadaConfiguration : BaseConfiguration
    {
        [Required(ErrorMessage = "Tedarikçi ID boş bırakılamaz")]
        [Display(Name = "Tedarikçi ID", Description ="Hepsiburada'dan alınan Merchant ID.")]
        public string MerchantId { get; set; }

        [Required(ErrorMessage = "API kullanıcı adı boş bırakılamaz")]
        [Display(Name = "API Kullanıcı Adı", Description = "Hepsiburada'dan alınan Username.")]
        public string APIUsername { get; set; }

        [Required(ErrorMessage = "API şifresi boş bırakılamaz")]
        [Display(Name = "API Şifre", Description = "Hepsiburada'dan alınan Password.")]
        public string APIPassword { get; set; }

        [Required(ErrorMessage = "Karar sütunu boş bırakılamaz.")]
        [Display(Name = "Aktfilik Sütunu", Description =  "Ürünün pazaryerine gönderilip gönderilmeyeceğinin kontrolü bu sütunda gerçekleştirilir.")]
        public Data.Constants.KorgunOzelKod ActivityColumn { get; set; }

        [Required(ErrorMessage = "Aktiflik değeri boş bırakılamaz.")]
        [Display(Name = "Aktiflik Değeri", Description = "Girilen değer aktiflik sütunundaki değerle eşleşirse ürün pazaryerine gönderilir.")]
        [MaxLength(25)]
        public string ActivityValue { get; set; }

        [Required(ErrorMessage = "Kargo firması girilmesi zorunludur")]
        [Display(Name = "Birincil Kargo Firması", Description = "Hepsiburadaya gönderilecek ürünler için birincil kargo firması.")]
        public string CargoCompany1 { get; set; }


        [Display(Name = "İkincil Kargo Firması", Description = "Hepsiburada gönderilecek ürünler için ikincil kargo firmasıdır. Zorunlu değildir.")]
        public string CargoCompany2 { get; set; }

        [Display(Name = "Tüm ürünler İçin Fiyat Ayarla", Description = "Tüm ürünler için fiyat arttırmak için kullanılır. Kategori için fiyat ayarlama girildiyse kullanılmaz.")]
        public int? PriceAdjustmentPercentage { get; set; }

        [Required]
        [Display(Name = "Entegrasyonu Başlat", Description = "İşaretlendiğinde entegrasyonu aktif hale getirir.")]
        public bool StartIntegration { get; set; }

        [Display(Name = "Ürün Akışını Aktifleştir", Description = "İşaretlendiğinde hepsiburadaya ürün akışını aktif hale getirir.")]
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

        [Required(ErrorMessage = "KG/DS seçeneğinin durumunu seçiniz")]
        [Display(Name = "KG/DS Girmeyi Aktifleştir", Description ="Her ürün için KG/DS seçmeyi etkinleştirir. Seçilmediği taktirde her ürün 1 kg/desi olarak hepsiburadaya gönderilecektir.")]
        public bool EnableCustomKgDs { get; set; }

        [Required(ErrorMessage = "Varsayılan Garanti zorunludur")]
        [Display(Name = "Varsayılan Garanti Aktif", Description = "Bütün ürünler için varsayılan garanti süresi girmek için kullanılır.")]
        public bool EnableDefaultWarrantyPeriod { get; set; }


        [Display(Name = "Varsayılan Garanti Süresi (Ay)", Description = "Bütün ürünler için varsayılan garanti süresi.")]
        public int? DefaultWarrantyPeriod { get; set; }

        [Required(ErrorMessage = "Varsayılan Kargo Süresü zorunludur")]
        [Display(Name = "Varsayılan Kargo Süresi Aktif", Description = "Ürünler için varsayılan kargolama süresi girmek için kullanılır.")]
        public bool EnableDefautlShipmentPeriod { get; set; }

        [Display(Name = "Varsayılan Kargolama Süresi", Description = "Bütün ürünler için varsayılan kargolama süresi.")]
        public int? DefaultShipmentPeriod { get; set; }

    }
}