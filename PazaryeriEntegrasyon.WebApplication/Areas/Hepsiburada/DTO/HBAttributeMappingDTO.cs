using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.DTO
{
    public class HBAttributeMappingDTO
    {
        public int ProductVariantId { get; set; }

        public string HBAttributeId { get; set; }
        
        public string HBAttributeName { get; set; }

        public string HBAttributeValueName { get; set; }

        public string CustomValue { get; set; }

        public string ProductBarcode { get; set; }

        public string PairID { get; set; }

        public bool MultiValue { get; set; }
    }
}
