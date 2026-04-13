using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewComponents
{
    public class CategorySelectList : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public CategorySelectList(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IViewComponentResult Invoke(int? preSelectedValue)
        {
            ViewBag.PreSelectedValue = preSelectedValue;
            return View(_categoryService.GetAllCategories());
        }
    }
}
