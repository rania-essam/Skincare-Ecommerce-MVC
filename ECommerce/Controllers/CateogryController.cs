using Ecommerce.BLL.IServices;
using Ecommerce.BLL.Services;
using Ecommerce.DAL;
using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PL.Controllers
{
    public class CateogryController : Controller
    {
        private readonly    ICateogryService _cateogryService;
        private readonly AppDbContext _context;
        private readonly IProductService _productService;

        public CateogryController(ICateogryService cateogryService, AppDbContext context , IProductService productService)
        {
            _cateogryService = cateogryService;
            _context = context;
            _productService= productService;

        }


        // Getting all products cateogry 

        [HttpGet("Category/{categoryId:int}")]
        public async Task<IActionResult> GetAllProducts(int categoryId)
        {
            if(categoryId <= 0)
            {
                return RedirectToAction("Index", "Home");
            }

        //    string catename = category.ToLower().Replace("care", "").Trim();


            var filteredProducts = await _productService.GetAllAsync(categoryId);

            if (!filteredProducts.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            if (categoryId == 1)
                ViewBag.CategoryName = "Skin Care";
            else if(categoryId==2)
                ViewBag.CategoryName = "Body Care";
            else if(categoryId==3)
                ViewBag.CategoryName = "Hair Care";

            return View(filteredProducts);
        }




    }
}
