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


     

        [HttpPost] // to send the data to the server

        public async Task<IActionResult> Register(CreateAccountVM accountVM)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return View(accountVM);
                }

                ApplicationUser user = new ApplicationUser()
                {
                    UserName = accountVM.FullName,
                    Email = accountVM.Email
             
                };
                var result = await _userManager.CreateAsync(user, accountVM.Password);


                if (result.Succeeded)
                {
                    if (user.UserName == "admin")
                    {
                        await _userManager.AddToRoleAsync(user, "Admin"); // 👈 default role
                    }
                    else await _userManager.AddToRoleAsync(user, "User"); // 👈 default role
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {

                    foreach (var error in result.Errors)
                    {
                        // This attaches the errors to the view context
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                return RedirectToAction("Index", "Home");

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
           var res= await _signInManager.PasswordSignInAsync(_login.Email,_login.Password,false,false);
          

            //if (res.Succeeded)
            //{
                

            //}
            //else ModelState.AddModelError("", "Invalid login attempt");

            //return Ok(res.Succeeded);
            return RedirectToAction("Index", "Home");
        }

    }
}
