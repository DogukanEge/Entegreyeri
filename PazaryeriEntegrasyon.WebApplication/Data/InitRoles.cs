using Microsoft.AspNetCore.Identity;
using PazaryeriEntegrasyon.WebApplication.Areas;
using PazaryeriEntegrasyon.WebApplication.Areas.Identity;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Data
{
    public class InitRoles
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public InitRoles(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async void Invoke()
        {
            if (await _roleManager.FindByNameAsync(Roles.Admin) == null)
            {
                var role = new ApplicationRole();
                role.Name = Roles.Admin;
                await _roleManager.CreateAsync(role);
            }

            if (await _roleManager.FindByNameAsync(Roles.Trendyol) == null)
            {
                var role = new ApplicationRole();
                role.Name = Roles.Trendyol;
                await _roleManager.CreateAsync(role);
            }

            if (await _roleManager.FindByNameAsync(Roles.Hepsiburada) == null)
            {
                var role = new ApplicationRole();
                role.Name = Roles.Hepsiburada;
                await _roleManager.CreateAsync(role);
            }
        }
    }
}
