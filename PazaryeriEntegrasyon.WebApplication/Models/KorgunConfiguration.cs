using System;
using System.ComponentModel.DataAnnotations;
using PazaryeriEntegrasyon.WebApplication.Util.ModelValidations;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class KorgunConfiguration : BaseConfiguration
    {
        [DataType(DataType.Url)]
        [Url(ErrorMessage = "Geçerli bir URL girmediniz")]
        [KorgunURL]
        [Required(ErrorMessage ="Web Servis URL'si zorunludur")]
        [Display(Name = "Korgün Web Servis Linki", Description = "Korgüne ait web servis URLsi.")]
        public string WebServiceUrl { get; set; }

        [Required(ErrorMessage ="Resim klasörü girilmesi zorunludur")]
        [Display(Name = "Resim Klasörü", Description ="Resim klasörüne ait ad. Alt alta klasör var ise resimler çekilemeyecektir.")]
        public string PictureBaseFolder { get; set; }

        [Required(ErrorMessage ="Lokasyon boş bırakılamaz")]
        [Display(Name ="Lokasyon", Description = "Siparişlerin oluşturulacağı lokasyon")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Müşteri il özel alanı boş bırakılamaz.")]
        [Display(Name = "Müşteri İl Sütunu", Description = "Fatura oluşturulurken il değerinin yazılacağı özelkod.")]
        public Data.Constants.MusteriIlIlceOzelKod MusteriIlKod { get; set; }

        [Required(ErrorMessage = "Müşteri ilçe alanı boş bırakılamaz.")]
        [Display(Name = "Müşteri İlçe Sütun", Description = "Fatura oluşturulurken ilçe değerinin yazılacağı özelkod.")]
        public Data.Constants.MusteriIlIlceOzelKod MusteriIlceKod { get; set; }        [
            
        Required(ErrorMessage = "Resnk ismi kodu boş bırakılamaz.")]
        [Display(Name = "Renk İsmi Kod Sütunu", Description = "Renk isminin korgünde bulunduğu kodu belirtir.")]
        public Data.Constants.RenkOzelKod RenkKod { get; set; }

        [Display(Name = "Sistem Entegrasyonu Etkin", Description = "Sistem entegrasyonunun durumu belirler.")]
        [Required(ErrorMessage ="Sistem entegrasyonun durumu zorunludur")]
        public bool StartIntegration { get; set; }

        [Display(Name = "Korgün Web Servis Versiyonu", Description = "Korün web servisinin aktif versiyonu.")]
        [Required(ErrorMessage = "Korgün web servis versiyon seçimi zorunludur")]
        public Data.Constants.KGWSVersion KGWSVersion { get; set; }

        [Display(Name = "Entegreyeri CDN Kullan", Description = "Entegreyeri CDN'ini aktif eder.")]
        [Required(ErrorMessage = "Entegreyeri CDN değeri belirtmek zorunludur.")]
        public bool CDNActive { get; set; }

        [Display(Name ="Entegreyeri CDN Firma Adı", Description = "Entegreyeri CDN Firma adıdır")]
        public string CDNCompanyName { get; set; }


        [Display(Name = "Ürün İsim Sütunu", Description = "Ürün isminin alınacağı sütun")]
        [Required(ErrorMessage = "Ürün isim sütunu seçilmesi zorunludur.")]
        public Data.Constants.ProductNameColumn ProductNameColumn { get; set; }

        [Display(Name = "Varsayılan para birimi", Description ="Para birimi bulunmayan ürünlerin varsayılan değeri")]
        public Data.Constants.DefaultCurrencyTpe? DefaultCurrencyTpe { get; set; }        
        
        [Display(Name = "Fiyat düzenleştirme", Description ="Fiyat güzelleştirme kullan.")]
        public bool BeautifyPrices { get; set; }

        [Display(Name = "Güvenli Stok", Description = "Güvenli stok kullan.")]
        public bool UseSafetyStock { get; set; }

        [Display(Name = "Güvenli Stok Miktarı", Description = "Kullanılacak olan güvenlik stoğu miktarı.")]
        [Range(0, int.MaxValue, ErrorMessage = "Geçerli bir değer giriniz.")]
        public int SafetyStockAmount { get; set; }

        [Display(Name = "Varsayılan Vergi No", Description = "Siparişlerde kullanılacak varsayılan vergi numarası.")]
        public string DefaultVergiNo { get; set; }

        [Display(Name = "Varsayılan Vergi Dairesi", Description = "Siparişlerde kullanılacak varsayılan vergi dairesi")]
        public string DefaultVergiDaire { get; set; }


        [Display(Name = "Sanal Stok Aktif", Description = "Pazaryerlerine Sanal Stok Gönderimi İçin Aktif Ediniz.")]
        public bool EnableVirtualStock { get; set; }

        [Display(Name = "Sanal Stok Adeti", Description = "Sanal stok aktifken eklenecek olan güvenlik stoğu miktarı.")]
        [Range(0, int.MaxValue, ErrorMessage = "Geçerli bir değer giriniz.")]
        public int VirtualStockCount { get; set; }


        [Display(Name = "Sanal Stok Kırılım Noktası", Description = "Sanal stok aktifken sanal stoğun eklenmeyeceği kırılım noktası.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir değer giriniz. Sıfırdan Büyük olmalı.")]
        public int VirtualStockBreakdownCount { get; set; }



    }
}
