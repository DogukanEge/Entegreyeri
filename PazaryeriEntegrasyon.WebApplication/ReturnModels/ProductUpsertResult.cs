using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ReturnModels
{
    public class ProductUpsertResult
    {
        public ProductUpsertResult()
        {
            ErrorMessages = new List<string>();
        }

        public string RequestId { get; set; }

        public List<string> ErrorMessages { get; set; }

        public bool HasErrors => ErrorMessages.Any();
    }
}
