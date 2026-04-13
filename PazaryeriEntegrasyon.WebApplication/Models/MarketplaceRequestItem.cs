using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class MarketplaceRequestItem : BaseEntity
    {
        public virtual MarketplaceRequestResult MarketplaceRequestResult { get; set; }

        public int MarketplaceRequestResultId { get; set; }

        public virtual Product Product { get; set; }

        public int ProductId { get; set; }

        public virtual ProductVariant ProductVariant { get; set; }

        public int ProductVariantID { get; set; }

        /// <summary>
        /// enum ProcessedAction
        /// </summary>
        public int ProcessedAction { get; set; }

        public string Result { get; set; }

        public int OldValue { get; set; }

        public int NewValue { get; set; }
    }
}
