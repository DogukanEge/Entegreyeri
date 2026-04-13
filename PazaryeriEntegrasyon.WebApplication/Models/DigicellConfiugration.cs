using System.ComponentModel.DataAnnotations;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class DigicellConfiugration : BaseConfiguration
    {
        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "API Anahtarı boş bırakılamaz.")]
        public string APIKey { get; set; }

        [Required(ErrorMessage = "Mesaj başlığı boş bırakılamaz.")]
        [StringLength(maximumLength: 14,ErrorMessage = "Mesaj başlığı 14 karakterden büyük bırakılamaz.")]
        public string Header { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}
