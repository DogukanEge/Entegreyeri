using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.DTO
{
    public class HBAttributePairingResult
    {
        public HBAttributePairingResult()
        {
            VariantRowGuid = new List<string>();
        }

        public bool PairedWithoutErrors { get; set; }

        public string ResultHTML { get; set; }

        public List<string> VariantRowGuid { get; set; }
    }
}
