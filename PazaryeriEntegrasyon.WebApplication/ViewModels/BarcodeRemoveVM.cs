using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class BarcodeRemoveVM
    {
        public BarcodeRemoveVM()
        {
            RemovedBarcodes = new List<string>();
        }

        public int RemovedProductCount { get; set; }

        public List<string> RemovedBarcodes { get; set; }
    }
}
