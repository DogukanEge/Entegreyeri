using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;


namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class TrendyolBrandMapping : BaseEntity
    {
        public Brand KorgunBrand { get; set; }

        public int KorgunBrandId { get; set; }

        public string TrendyolBrandName { get; set; }

        public int TrendyolBrandId { get; set; }
    }
}
