using Ecommerce.BLL.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PL.Controllers
{
    public class HomeController : Controller
    {

        private readonly IProductService _productService;
        private readonly IContactService _contactService;

        public HomeController(IProductService productService, IContactService contactService)
        {
            _productService = productService;
            _contactService = contactService;
        }

        public async Task<IActionResult> Index()
        {
            var allProducts = await _productService.GetAllAsync();
            var featuredProducts = allProducts.Take(4);

            return View(featuredProducts);
        }
        public IActionResult About()
        {
            return View();
        }




        [HttpGet]
        public async Task<IActionResult> Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string name, string email, string message)
        {

            await _contactService.SendMessageAsync(name, email, message);

            ViewBag.SuccessMessage = "Thank you! Your message has been sent.";
            return View();
        }







    }
}
