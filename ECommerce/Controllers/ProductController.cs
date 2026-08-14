using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.IServices;
using Ecommerce.BLL.Services;
using Ecommerce.DAL;
using ECommerce.PL.Helpers;
using ECommerce.PL.ViewModels.ProductVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ECommerce.PL.Controllers
{
    public class ProductController : Controller
    {

        private  readonly IProductService _productService;
        private readonly AppDbContext _context;
        private readonly ICateogryService _cateogryService;

        public ProductController(AppDbContext context , IProductService productService , ICateogryService cateogryService)
        {
            _context = context;
            _productService = productService;
            _cateogryService = cateogryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }







        [HttpGet("Product/Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
    
            var productDto = await _productService.GetByIdAsync(id);

            if (productDto == null)
            {
                return NotFound();
            }

            var viewModel = new ProductDetailsViewModel
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Price = productDto.Price,
                Description = productDto.Description,
                StockQuantity = productDto.StockQuantity,
                Brand = productDto.Brand,
                SkinType = productDto.SkinType.ToString(), 
                ImageUrl = productDto.ImageUrl,
                IsBestseller = productDto.IsBestseller,
                IsNew = productDto.IsNew,
                Rating = productDto.Rating,
                ReviewCount = productDto.ReviewCount
            };

            return View(viewModel);
        }

        //Add Product
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _cateogryService.GetAllAsync();

            var viewModel = new CreateProductViewModel
            {
                Categoriesdropdown = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categoriesList = await _cateogryService.GetAllAsync();
                model.Categoriesdropdown = categoriesList.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                });

                return View(model);
            }

            if (model.CategoryId < 1 || model.CategoryId > 3)
            {
                return NotFound("Category not found. Please select a valid category.");
            }

            var selectedCategory = await _cateogryService.GetByIdAsync(model.CategoryId);
            string folderName = selectedCategory != null ? selectedCategory.Name.ToLower().Replace(" ", "-") : "general";

            string imageUrl = await DocumentSettings.UploadFileAsync(model.Image, folderName);


           
            var productDto = new AddProductDto
            {
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                ImageURL = imageUrl,
                StockQuantity = model.StockQuantity,
                Brand = model.Brand,
                SkinType = model.SkinType,
                IsBestseller = model.IsBestseller,
                IsNew = model.IsNew,
                CategoryId = model.CategoryId
            };

            await _productService.AddAsync(productDto);

            return RedirectToAction("Index", "Home");
        }

        //Delete Product

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            await _productService.SaveUserData();
            return RedirectToAction("Index", "Home");
        }





        //Update Product 

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var productDto = await _productService.GetByIdAsync(id);

            if (productDto == null)
            {
                return NotFound();
            }

            var viewModel = new EditProductViewModel
            {
                ProductId = productDto.Id,
                CategoryId = productDto.CateogryId,   
                Name = productDto.Name,
                Price = productDto.Price,
                Description = productDto.Description,
                StockQuantity = productDto.StockQuantity,
                Brand = productDto.Brand,
                SkinType = productDto.SkinType,
                ExistingImageUrl = productDto.ImageUrl
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string imageUrl = model.ExistingImageUrl;

            if (model.Image != null)
            {
                var selectedCategory = await _cateogryService.GetByIdAsync(model.CategoryId);
                string folderName = selectedCategory != null ? selectedCategory.Name.ToLower().Replace(" ", "-") : "general";

                imageUrl = await DocumentSettings.UploadFileAsync(model.Image, folderName);
            }

            var updateDto = new UpdateProductDto
            {
                ProductId = model.ProductId,
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                StockQuantity = model.StockQuantity,
                Brand = model.Brand,
                SkinType = model.SkinType,
                ImageUrl = imageUrl
            };

            await _productService.UpdateAsync(updateDto);

            await _productService.SaveUserData();

            return RedirectToAction("Details", new { id = model.ProductId });
        }


        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            var results = await _productService.SearchAsync(q);
            ViewBag.SearchQuery = q;
            return View(results);
        }


    }
}
