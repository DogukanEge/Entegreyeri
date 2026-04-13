using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels
{
    public class TrendyolConfigVM
    {
        public TrendyolConfiguration TrendyolConfiguration { get; set; }
        public List<TrendyolClient.Model.ShipmentProvider> ShipmentProviders { get; set; }
    }
}
