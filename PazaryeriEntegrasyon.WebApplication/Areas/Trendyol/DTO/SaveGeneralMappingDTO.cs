using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO
{
    public class SaveGeneralMappingDTO
    {
        public Marketplace Marketplace { get; set; }

        public int CategoryId { get; set; }

        public string AttributeId { get; set; }

        public string AttributeName { get; set; }

        public string AttributeValue { get; set; }

        public string AttributeValueName { get; set; }

        public string AttributeCustomValue { get; set; }

        public string CategoryName { get; set; }

        public string RowGuid { get; set; }

        public string XKod { get; set; }

        public string XTanim { get; set; }

        public string YKod { get; set; }

        public string YTanim { get; set; }
    }
}
