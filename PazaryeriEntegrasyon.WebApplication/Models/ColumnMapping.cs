using System.ComponentModel.DataAnnotations;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class ColumnMapping : BaseConfiguration
    {
        [Display(Name ="Liste Fiyat Sütunu")]
        [Required(ErrorMessage = "Liste fiyatının alınacağı değer boş bırakılamaz.")]

        public PriceColumn ListPriceColumn { get; set; }
        [Display(Name = "Satış Fiyatı Sütunu")]
        [Required(ErrorMessage = "Ürün satış fiyatının alınacağı değer boş bırakılamaz.")]
        public PriceColumn  SalePriceColumn { get; set; }

        [Display(Name = "Marka Sütunu")]
        [Required(ErrorMessage = "Markanın seçileceği alan boş bırakılamaz.")]
        public BrandColumn BrandColumn { get; set; }

        [Display(Name = "Kategori Sütunu")]
        [Required(ErrorMessage ="Kategorinin seçileceği alan boş bırakılamaz.")]
        public CategoryColumn CategoryColumn { get; set; }


        [Display(Name = "Resim Eşleştirme Kolonu")]
        public PictureMapColumn? PictureMapColumn { get; set; }
    }
}
