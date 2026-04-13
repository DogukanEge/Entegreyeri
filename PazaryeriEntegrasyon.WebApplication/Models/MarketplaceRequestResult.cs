using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class MarketplaceRequestResult : BaseEntity
    {
        /// <summary>
        /// enum Date.Marketplace
        /// </summary>
        public int MarketPlace { get; set; }

        /// <summary>
        /// Trendyol: BatchRequestId
        /// </summary>
        public string RequestIDForChecks { get; set; }

        public RequestStatus Status { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime? LatsCheckDate { get; set; }

        public virtual ICollection<MarketplaceRequestItem> MarketplaceRequestItems { get; set; }


    }
}
