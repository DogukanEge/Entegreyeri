using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.Controllers
{
    public class BrandController : BaseController
    {
        private readonly IHepsiburadaMappingService _hepsiburadaMappingService;

        public BrandController(IHepsiburadaMappingService hepsiburadaMappingService)
        {
            _hepsiburadaMappingService = hepsiburadaMappingService;
        }


        public IActionResult Pairings(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _hepsiburadaMappingService.GetNotMappedCategories();

            if (search != null)
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Name.Contains(search));
            }

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult RemovePairing(int mappingId)
        {
            var existingMapping = _hepsiburadaMappingService.GetBrandMappingById(mappingId);

            if (existingMapping == null)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status204NoContent,
                    Value = "Eşleştirme bulunamadı."
                };
            }

            try
            {
                _hepsiburadaMappingService.RemoveBrandMapping(existingMapping);
            }
            catch (Exception)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme kaldırılırken hata oluştur. Sayfayı yenileyip tekrar deneyin"
                };
            }

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status200OK,
                Value = "Eşleştirme kaldırıldı"
            };

        }

        public IActionResult Paired(string search, int? pageNumber = 1, int? pageSize = 25)
        {
            var data = _hepsiburadaMappingService.GetAllBrandMappings();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                ViewBag.Search = search;
                data = data.Where(o => o.Brand.Name == search || o.HepsiburadaBrandName.Contains(search));
            }

            data = data.Include(o => o.Brand);

            return View(data.ToPagedList((int)pageNumber, (int)pageSize));
        }

        public JsonResult SavePairings([FromBody] List<HepsiburadaBrandMapping> hepsiburadaBrandMappings)
        {
            if (hepsiburadaBrandMappings.Count == 0)
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirmeler boş."
                };

            try
            {
                _hepsiburadaMappingService.InsertBrandMapping(hepsiburadaBrandMappings);
            }
            catch (Exception)
            {
                return new JsonResult(new { })
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Value = "Eşleştirme gerçekleştirilemedi."
                };
            }

            return new JsonResult(new { })
            {
                StatusCode = StatusCodes.Status201Created,
                Value = "Eşleştirmeler başarılı."
            };
        }
    }
}
