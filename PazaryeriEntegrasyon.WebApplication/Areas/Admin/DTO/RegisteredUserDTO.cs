using PazaryeriEntegrasyon.WebApplication.Areas.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Admin.DTO
{
    public class RegisteredUserDTO
    {
        public ApplicationUser User { get; set; }

        public List<string> AppliedRoles { get; set; }
    }
}
