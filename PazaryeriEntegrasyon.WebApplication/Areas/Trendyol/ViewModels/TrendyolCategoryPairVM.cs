using Microsoft.AspNetCore.Mvc.Rendering;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels
{
    public class TrendyolCategoryPairVM
    {
        public List<NodeDTO> TrendyolCategories { get; set; }

        public IPagedList<Category> Categories { get; set; }

    }
}
