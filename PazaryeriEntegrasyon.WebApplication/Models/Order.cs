using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class Order : BaseEntity
    {
        /// <summary>
        /// Pazaryerlerinden gelen sipariş numarası
        /// </summary>
        public string OrderNumber { get; set; }

        /// <summary>
        /// Data.Constants.Marketplace enum
        /// </summary>
        public int Marketplace { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal? TotalDiscount { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; }

        public virtual Customer Customer { get; set; }

        public int CustomerId { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }

        public bool ProcessedInKorgun { get; set; }

        public DateTime? KorgunProcessedDate { get; set; }
        public string CargoCompany { get; set; }
        public string CargoTrackingCode { get; set; }
        public string PackageNumber { get; set; }

    }
}
