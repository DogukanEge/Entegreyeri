using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.ViewComponents
{
    public class TrendyolCategoryList : ViewComponent
    {
        private readonly ITrendyolCategoryService _trendyolCategoryService;
        private readonly ITrendyolCacheManager _trendyolCacheManager;

        public TrendyolCategoryList(ITrendyolCategoryService trendyolCategoryService,
                                    ITrendyolCacheManager trendyolCacheManager)
        {
            _trendyolCategoryService = trendyolCategoryService;
            _trendyolCacheManager = trendyolCacheManager;
        }

        public IViewComponentResult Invoke(Models.Product productVariant, Guid matchGuid)
        {
            ViewBag.Product = productVariant;
            ViewBag.MatchGuid = matchGuid;

            CategoryTreeDTO trendyolCategories = _trendyolCacheManager.GetCategoryTreeDTO();

            if (trendyolCategories == null)
            {
                trendyolCategories = _trendyolCategoryService.GetAllCategories();
            }

            return View(trendyolCategories.Categories.Flatten(c => c.SubCategories).ToList());
        }
    }
}
