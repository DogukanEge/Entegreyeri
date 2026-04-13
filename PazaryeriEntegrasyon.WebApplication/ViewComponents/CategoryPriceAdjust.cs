using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using PazaryeriEntegrasyon.WebApplication.ViewModels;

namespace PazaryeriEntegrasyon.WebApplication.ViewComponents
{
    public class CategoryPriceAdjust : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IPriceAdjustmentService _priceAdjustmentSerice;

        public CategoryPriceAdjust(ICategoryService categoryService,
                                            IPriceAdjustmentService trendyolPriceAdjustmentService)
        {
            _categoryService = categoryService;
            _priceAdjustmentSerice = trendyolPriceAdjustmentService;
        }

        public IViewComponentResult Invoke(int marketplace)
        {
            var allCategories = _categoryService.GetAllCategories();

            List<CategoryPriceAdjustment> categoryPriceAdjusts = new List<CategoryPriceAdjustment>();

            foreach (var category in allCategories)
            {
                var priceAdjustment = _priceAdjustmentSerice.GetPriceAdjustmentForCategoryId(category.Id, (Data.Constants.Marketplace)marketplace);
            
                if(priceAdjustment != null)
                {
                    categoryPriceAdjusts.Add(priceAdjustment);
                }
                else
                {
                    categoryPriceAdjusts.Add(new CategoryPriceAdjustment()
                    {
                        Category = category,
                        CategoryId = category.Id,
                        Marketplace = marketplace
                    });
                }
            }

            ViewBag.Marketplace = marketplace;
            return View(categoryPriceAdjusts);
        }
    }
}
