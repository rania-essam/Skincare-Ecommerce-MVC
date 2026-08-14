using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ECommerce.PL.Controllers
{
    public class OrderController : Controller
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderService _orderService;



        public OrderController(UserManager<ApplicationUser> userManager, IOrderService orderService)
        {
            _userManager = userManager;
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {


            var userId = _userManager.GetUserId(User);



            if (userId == null)
                return RedirectToAction("Login", "Account");


          var order = await  _orderService.GetOrderByIdAsync(id , userId);


            ViewBag.OrderId = id;

            if (order == null)
            {
                return NotFound();
            }



            return View(order);
        }
    }
}
