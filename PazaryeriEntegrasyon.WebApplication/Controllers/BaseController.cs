using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PazaryeriEntegrasyon.WebApplication.Controllers
{
    [Authorize]
    public abstract class BaseController : Controller
    {
        public IActionResult ErrorPage(string errorMessage)
        {
            return View("~/Views/Shared/CustomError.cshtml", errorMessage);
        }
    }
}