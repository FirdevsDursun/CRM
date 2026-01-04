using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Respnses;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        // Dependency Inversion: Bağımlılıkların geri döndürülmesi. Bu yapı sayesinde uygulamamız başlatılırken yapıcı metotların parametrelerinin tembel yükleme olarak çalışmasını sağlar. new operatörünü tek bir noktadan yönetiriz.
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<ApplicationUserRole> roleManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<ApplicationUserRole> roleManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.signInManager = signInManager;
        }

        public Task<IResult> ChangePasswordAsync(string oldPassword, string newPassword, string confirmPassword)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> ForgotPasswordAsync(string email)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult> LoginAsync(LoginDTO model)
        {
            try
            {
                var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    return new SuccessResult();
                }
                else if (result.IsLockedOut)
                {
                    return new ErrorResult(["Hesabınız kilitlenmiştir, yöneticiniz ile irtibata geçin!"]);
                }
                else if (result.IsNotAllowed)
                {
                    return new ErrorResult(["Hesabınız henüz doğrulanmamıştır, lütfen e-posta adresinizi kontrol ediniz."]);
                }
                else
                {
                    return new ErrorResult(["Geçersiz giriş denemesi."]);
                }
            }
            catch (Exception ex)
            {

                return new ErrorResult([ex.Message]);
            }
        }

        public async Task<IResult> LogoutAsync()
        {
            try
            {
                await signInManager.SignOutAsync();
                return new SuccessResult();

            }
            catch (Exception ex)
            {
                return new ErrorResult([ex.Message]);
            }
        }

        public async Task<IResult> RegisterAsync(RegisterDTO model, bool isAdmin = false)
        {
            try
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName
                };
                var result = await userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    if (isAdmin)
                    {
                        if (!roleManager.Roles.Any(x => x.Name == "Admin"))
                        {
                            await roleManager.CreateAsync(new ApplicationUserRole { Name = "Admin" });
                        }
                        await userManager.AddToRoleAsync(user, "Admin");
                    }
                    else
                    {
                        if (!roleManager.Roles.Any(x=>x.Name == "SalesPerson"))
                        {
                            await roleManager.CreateAsync(new ApplicationUserRole { Name = "SalesPerson" } );
                        }
                        await userManager.AddToRoleAsync(user, "SalesPerson");
                    }
                    return new SuccessResult();
                }
                else
                {
                    return new ErrorResult(result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                return new ErrorResult([ex.Message]);
            }
        }

        public Task<IResult> ResetPasswordAsync(string newPassword, string confirmPassword, string auth_token)
        {
            throw new NotImplementedException();
        }
    }




}
