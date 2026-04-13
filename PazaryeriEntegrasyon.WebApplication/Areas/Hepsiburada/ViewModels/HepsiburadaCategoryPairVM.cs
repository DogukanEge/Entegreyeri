using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.ViewModels
{
    public class HepsiburadaCategoryPairVM
    {
        public List<CategoryDTO> HBCategoryDTOs { get; set; }

        public IPagedList<Category> Categories { get; set; }
    }
}
