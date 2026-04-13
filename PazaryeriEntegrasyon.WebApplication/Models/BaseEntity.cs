using System.ComponentModel.DataAnnotations;


namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
