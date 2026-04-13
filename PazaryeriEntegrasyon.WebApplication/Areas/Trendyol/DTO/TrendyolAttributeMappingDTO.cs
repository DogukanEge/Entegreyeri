using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.DTO
{
    public class TrendyolAttributeMappingDTO
    {
        /// <summary>
        /// Ürün varyantı
        /// </summary>
        public ProductVariant ProductVariant { get; set; }


        /// <summary>
        /// Varyanta ait CategoryDTO
        /// </summary>
        public CategoryDTO CategoryDTO { get; set; }

        public bool? HasProcessedAttributes { get; set; }
    }
}
