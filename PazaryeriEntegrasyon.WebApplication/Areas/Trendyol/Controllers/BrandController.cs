using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.Controllers
{
    public class BrandController : BaseController
    {
        private readonly IBrandService _brandService;
        private readonly ITrendyolBrandService _trendyolBrandService;
        private readonly ITrendyolMappingServices _trendyolMappingServices;
        public BrandController(IBrandService brandService,
                               ITrendyolBrandService trendyolBrandService,
                               ITrendyolMappingServices trendyolMappingServices)
        {
            _brandService = brandService;
            _trendyolBrandService = trendyolBrandService;
            _trendyolMappingServices = trendyolMappingServices;
        }

        public IActionResult Pairings(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _brandService.GetNotMappedTrendyolBrands();

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Id.ToString() == search || o.Name.Contains(search));
            }

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult Search(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
                return Json("Eksik veya hatalı giriş!");


            var brands = _trendyolBrandService.GetBrandsByName(brand);

            if (brands == null || brands.Count == 0)
                return Json("Bulunamadı");

            return Json(_trendyolBrandService.GetBrandsByName(brand));
        }

        public IActionResult Save([FromBody] List<TrendyolBrandMapping> TrendyolBrandPairs)
        {
            try
            {
                _trendyolMappingServices.InsertBrandMapping(TrendyolBrandPairs);
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status201Created,
                    Value = "Eşleştirme başarılı"
                };
            }
            catch (Exception ex)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme sırasında hata oluştu"
                };
            }
        }

        public IActionResult Paired(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _trendyolMappingServices.GetAllBrandMappingsAsIQueryable();

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.KorgunBrand.Name.Contains(search) || o.TrendyolBrandName.Contains(search));
            }

            data = data.Include(o => o.KorgunBrand);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public IActionResult Remove(int mappingId, string search, int? pageNumber = 1, int? pageSize = 25)
        {
            _trendyolMappingServices.RemoveBrandMapping(mappingId);

            return RedirectToAction("Paired", new { search = search, pageNumber = pageNumber, pageSize = pageSize });
        }
    }
}
