using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IActiveMarketplaceService
    {
        bool HepsiburadaActive();

        bool TrendyolActive();
    }
}
