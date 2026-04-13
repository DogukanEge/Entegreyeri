using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewComponents
{
    public class BrandSelectList : ViewComponent
    {
        private readonly IBrandService _brandService;

        public BrandSelectList(IBrandService brandService)
        {
            _brandService = brandService;
        }

        public IViewComponentResult Invoke(int? preselectedValue)
        {
            ViewBag.PreSelectedValue = preselectedValue;
            return View(_brandService.GetAllBrands());
        }
    }
}
