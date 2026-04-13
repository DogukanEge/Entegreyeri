using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Admin.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Area("Admin")]
    public abstract class BaseController : PazaryeriEntegrasyon.WebApplication.Controllers.BaseController
    {
    }
}
