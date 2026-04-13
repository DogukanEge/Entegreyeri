using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class PassiveProduct : BaseEntity
    {
        public int EntityId { get; set; }

        public PassiveEntityType PassiveType { get; set; }

        public Marketplace Marketplace { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
