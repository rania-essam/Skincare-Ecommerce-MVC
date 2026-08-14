using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using ECommerce.PL.ViewModels.Userauth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PL.Controllers
{
    public class AuthController : Controller
    {

        // 2 SERVICES USER AND SIGN IN FROM IDENTITY TO MAKE THE AUTHENTICATION PROCCESS
        //USER ==> Create Accounts

        private UserManager<ApplicationUser> _userManager;
        private SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(UserManager<ApplicationUser>  usermanager , SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
       {
            _userManager = usermanager;
            _signInManager = signInManager;
            _roleManager = roleManager;

        }

        //Register 
        [HttpGet]  // to show the register form


        public async Task<IActionResult> Register()
        {
            return View();
        }


     

        [HttpPost] 

        public async Task<IActionResult> Register(RegisterVM accountVM)
        {
            try
            {
                ApplicationUser user = new ApplicationUser()
                {
                    UserName = accountVM.Email,
                    Email = accountVM.Email
             
                };
                var result = await _userManager.CreateAsync(user, accountVM.Password);


                if (result.Succeeded)
                {
                    
                    await _userManager.AddToRoleAsync(user, "User");

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(accountVM);

            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
          


        }

        //Login


        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult>  Login(LoginVM _login)
        {
            if (!ModelState.IsValid)
            {
                return View(_login);
            }
            var user = await _userManager.FindByEmailAsync(_login.Email);
            if (user != null)
            {
                var res = await _signInManager.PasswordSignInAsync(user.UserName, _login.Password, _login.RememberMe, false);
                if (res.Succeeded) return RedirectToAction("Index", "Home");
            }


            ModelState.AddModelError("", "Invalid login attempt");

            return View(_login);

        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

    }
}
