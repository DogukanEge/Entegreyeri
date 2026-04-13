using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Services;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.Controllers
{
    public class PublishedProductsController : BaseController
    {
        private readonly IPublishedProductService _publishedProductService;

        public PublishedProductsController(IPublishedProductService publishedProductService)
        {
            _publishedProductService = publishedProductService;
        }

        public IActionResult Index(string search, int? pageNumber = 1, int? pageSize = 25)
        {

            if (search != null)
            {
                ViewBag.Search = search;
            }

            var products = _publishedProductService.GetPagedPublishedProductsForMarketplace(Data.Constants.Marketplace.Hepsiburada, search, (int)pageNumber, (int)pageSize, out int totalCount);

            return View(new StaticPagedList<Models.Product>(products, (int)pageNumber, (int)pageSize, totalCount));
        }
    }
}
