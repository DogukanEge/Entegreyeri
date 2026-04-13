using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class FilterVM
    {
        public List<Category> Categories { get; set; }

        public List<Brand> Brands { get; set; }
    }
}
