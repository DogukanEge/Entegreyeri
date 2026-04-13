using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    /// <summary>
    /// Markeyplacede publish edilen productlar.
    /// </summary>
    public class PublishedProduct : BaseEntity
    {

        public Product Product { get; set; }

        public int ProductId { get; set; }


        public int ProductVariantId { get; set; }

        public ProductVariant ProductVariant { get; set; }

        /// <summary>
        /// Data.Constans.Marketplace Enum
        /// </summary>
        public int Marketplace { get; set; }

        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data.Constants.PublishedProductStatus Enum
        /// </summary>
        public int Status { get; set; }
    }
}
