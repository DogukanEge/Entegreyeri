using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.Util.ModelValidations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.DTO
{
    public class DerivedProductDTO
    {
        public DerivedProductDTO()
        {
            Pictures = new List<string>();
        }

        [Required(ErrorMessage = "Bağlı ürün seçimi zorunludur.")]
        public int ParentVariantId { get; set; }

        [Required(ErrorMessage = "Ürün ismi zorunludur")]
        [MinLength(10, ErrorMessage ="Ürün ismi minumun 10 karakterden oluşmalıdır.")]
        [MaxLength(200, ErrorMessage = "Ürün ismi 200 karakteri aşamaz.")]
        public string Name { get; set; }

        public string Description { get; set; }

        public int PieceCount { get; set; }

        [Required(ErrorMessage = "Ürün fiyatı zorunludur.")]
        [Range(1, 500000, ErrorMessage = "Ürün fiyatı 1 ve 500,000 aralığında olmalıdır.")]
        [PricesComparision("ListPrice", ErrorMessage = "Liste fiyatı satış fiyatından büyük olamaz.")]
        public double SalePrice { get; set; }

        public double? ListPrice { get; set; }

        public bool GenerateBarcode { get; set; }

        [ConditionalStringLength("GenerateBarcode", 10, 13, ErrorMessage = "Barkod uzunluğu 10 ve 13 karakter aralığında olmalıdır.")]
        public string Barcode { get; set; }

        public bool UseCustomPictures { get; set; }

        [ConditionalListLength("UseCustomPictures", 1, 5, ErrorMessage = "Bağlı olmayan resim seçildiğinde en az 1, en fazla 5 resim girişi yapılmalıdır.")]
        [ListOfStringURLs(ErrorMessage = "Girdiğiniz resim URL'leri geçerli değil.")]
        public List<string> Pictures { get; set; }
    }
}
