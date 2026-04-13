using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO
{
    public class TrendyolProductAttributeMappingDTO
    {
        public Product Product { get; set; }

        public List<TrendyolAttributeMappingDTO> TrendyolAttributeMappingDTOs { get; set; }

        public TrendyolCategoryMapping TrendyolCategoryMapping { get; set; }

    }
}
