using Ecommerce.BLL.IServices;
using ECommerce.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.BLL.Dtos;
using ECommerce.PL.ViewModels.UserVms;
using Microsoft.AspNetCore.Authorization;
namespace ECommerce.PL.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }



        // add user

        [HttpGet]
        [Authorize(Roles ="Admin")]
        public IActionResult AddUser()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(AddUserVM addUser)
        {
            if (!ModelState.IsValid)
            {
                return View(addUser);
            }

            AddUserDto user = new AddUserDto()
            {
                email = addUser.UserEmail,
                UserName = addUser.UserName,
                Gender = addUser.Gender,
                Address = addUser.Address,
                phonenumber = addUser.phonenumber
            };

            await _userService.AddUser(user);
            await _userService.SaveUserData();

            return RedirectToAction("ShowAll");
        }



        //show user
        [HttpGet]
        public async Task<IActionResult> ShowUser(string id)
        {
            if (!ModelState.IsValid)
            {
                return View("Model State is invalid ");
            }
            var user = await _userService.GetUserByIDAsync(id);

            ShowUserVM showUserVM = new ShowUserVM()
            {
                ID=user.id,
                NAME=user.Name,
                email=user.Email,
                address=user.Address


            };
            if (user == null)
                throw new Exception("User Not Found");
        
            return View(showUserVM);
        }

        // update user

        [HttpGet]
        public async Task<IActionResult> UpdateUser( string id )
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var user = await _userService.GetUserByIDAsync(id);
            UpdateUserVm send = new UpdateUserVm()
            {
                name = user.Name,
                Email = user.Email,
                ID=user.id
            };

            return View(send);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(UpdateUserVm useru)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            await _userService.UpdateUser(useru.ID, useru.name);
            await _userService.SaveUserData();

            return RedirectToAction("ShowAll");

        }

        // delete user 


        // GET — shows the confirmation page
        [HttpGet]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (!ModelState.IsValid)
            {
                return View("Model State is Unvalid ");
            }
            var users = await _userService.GetAllUsersAsync();
            var user = users.FirstOrDefault(u => u.id == id);

            if (user == null)
                return NotFound();

            var vm = new ShowUserVM
            {
                ID = user.id,
                NAME = user.Name,
                email = user.Email
            };

            return View(vm);
        }


        //// POST — actually deletes
        [HttpPost, ActionName("DeleteUser")]
        public async Task<IActionResult> DeleteUserConfirmed(string id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            await _userService.GetUserByIDAsync(id);
            await _userService.DeleteUser(id);
            await _userService.SaveUserData();

            return RedirectToAction("ShowAll");
        }




        // show all users


        // /user/showall

        [HttpGet]
        public async Task<IActionResult> ShowAll()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var users = await _userService.GetAllUsersAsync();

            var result = users.Select(u => new ShowUserVM
            {
                ID = u.id,
                email = u.Email,
                NAME = u.Name,
                address=u.Address
            });

            return View(result);
        }

    }
}
