using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Areas.Admin.DTO;
using PazaryeriEntegrasyon.WebApplication.Areas.Identity;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Admin.Controllers
{
    public class Users : BaseController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public Users(UserManager<ApplicationUser> userManager,
                     RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var dto = new List<RegisteredUserDTO>();

            var registeredUsers =  _userManager.Users.ToList();

            foreach(var user in registeredUsers)
            {
                var rolesForUser = await _userManager.GetRolesAsync(user);

                if (rolesForUser.Contains(Roles.Admin))
                    continue;

                dto.Add(new RegisteredUserDTO()
                {
                    AppliedRoles = rolesForUser.ToList(),
                    User = user
                });
            }
           
            return View(dto);
        }

        public async Task<IActionResult> Edit(string userId)
        {
            var dto = new RegisteredUserDTO();
            var user = _userManager.Users.Where(o => o.Id == userId).Single();

            if (user == null)
                throw new ArgumentNullException();

            var rolesForUser = await _userManager.GetRolesAsync(user);

            if (rolesForUser.Contains(Roles.Admin))
                return ErrorPage("Admin kullanıcısında rol değişikliği yapılamaz");

            dto.AppliedRoles = rolesForUser.ToList();
            dto.User = user;

            return View(dto);
        }

        public IActionResult CreateUser()
        {
            return View(new ApplicationUser());
        }

        public async Task<IActionResult> EditUser([FromBody] UserDTO user)
        {
            var applicaitonUser = _userManager.Users.Where(o => o.Id == user.Id).SingleOrDefault();

            if(applicaitonUser == null)
                return new JsonResult(new { })
                {
                    StatusCode = 400,
                    Value = "Kullanıcı bulunamadı."
                };

            if(!string.IsNullOrWhiteSpace(user.Password) && !string.IsNullOrWhiteSpace(user.ConfirmPassword))
            {
                if(user.Password != user.ConfirmPassword)
                    return new JsonResult(new { })
                    {
                        StatusCode = 400,
                        Value = "Girilen şifreler eşleşmiyor."
                    };

                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(applicaitonUser);
                var result = await _userManager.ResetPasswordAsync(applicaitonUser, resetToken, user.Password);

                if(!result.Succeeded)
                    return new JsonResult(new { })
                    {
                        StatusCode = 400,
                        Value = $"Şifre değiştirilemedi. Hata: {string.Join(',', result.Errors.Select(o => o.Description))}."
                    };
            }

            var appliedRoles = await _userManager.GetRolesAsync(applicaitonUser);

            var newRoles = user.Marketplaces.Except(appliedRoles.ToList());

            var roleResults = "";

            var addToRolesResult = await _userManager.AddToRolesAsync(applicaitonUser, newRoles);

            var rolesToRemove = appliedRoles.ToList().Except(user.Marketplaces.ToList());

            var removeFromRolesResult = await _userManager.RemoveFromRolesAsync(applicaitonUser, rolesToRemove);

            if(addToRolesResult.Succeeded && removeFromRolesResult.Succeeded)
                return new JsonResult(new { })
                {
                    StatusCode = 200,
                    Value = "Kullanıcı güncellendi."
                };

            var errorMessages = new List<string>();
            errorMessages.AddRange(addToRolesResult.Errors.Select(o => o.Description));
            errorMessages.AddRange(removeFromRolesResult.Errors.Select(o => o.Description));
            return new JsonResult(new { })
            {
                StatusCode = 400,
                Value = $"Rol ekleme ve çıkarmada hata. Hata : {string.Join(',', errorMessages)}."
            };

        }

        [HttpPost]
        public async Task<IActionResult> RegisterNewUser([FromBody] UserDTO user)
        {
            if(user.ConfirmPassword != user.Password)
                return new JsonResult(new { })
                {
                    StatusCode = 400,
                    Value = "Girilen şifreler birbirleriyle eşleşmiyor."
                };
            var applicationUser = new ApplicationUser { UserName = user.Email, Email = user.Email };

            var result = await _userManager.CreateAsync(applicationUser, user.Password);

            if (!result.Succeeded)
            {
                return new JsonResult(new { })
                {
                    StatusCode = 400,
                    Value = string.Join("-",result.Errors.Select(o => o.Description))
                };
            }


            string roleError = "";
            foreach (var role in user.Marketplaces)
            {
                var roleResult = await _userManager.AddToRoleAsync(applicationUser, role);
                if (!roleResult.Succeeded)
                {
                    roleError += $" {roleResult.Errors.Select(o => o.Description)}";
               

                    if (!string.IsNullOrEmpty(roleError))
                    {
                        var deleteResult = await _userManager.DeleteAsync(applicationUser);


                        if (!deleteResult.Succeeded)
                        {
                            var deleteResultError = string.Join(',', deleteResult.Errors.Select(o => o.Description).ToList());
                            return new JsonResult(new { })
                            {
                                StatusCode = 400,
                                Value = $"Kullanıcıya rol atanır iken hata oluştu. Hata: {roleResult}. Oluşturulan kullanıcı silinmeye çalışıldı fakat silinemedi. Kullanıcı silinirken oluşan hata: {deleteResultError}"
                            };
                        }
                    }

                    return new JsonResult(new { })
                    {
                        StatusCode = 400,
                        Value = $"Kullanıcıya rol atanır iken hata oluştu. Hata: {roleResult}. Oluşturulan kullanıcı silindi"
                    };

                }
            }

            return new JsonResult(new { })
            {
                StatusCode = 200,
                Value = "Kullanıcı başarıyla oluşturuldu oluşturuldu."
            };
        }
    }
}
