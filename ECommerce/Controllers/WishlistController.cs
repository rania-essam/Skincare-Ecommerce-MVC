using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PL.Controllers
{

    [Authorize]
    public class WishlistController : Controller
    {
            private readonly IWishlistService _wishlistService;
            private readonly UserManager<ApplicationUser> _userManager;

            public WishlistController(IWishlistService wishlistService, UserManager<ApplicationUser> userManager)
            {
                _wishlistService = wishlistService;
                _userManager = userManager;
            }

            [HttpGet]
            public async Task<IActionResult> Index()
            {
                var userId = _userManager.GetUserId(User);
                var wishlist = await _wishlistService.GetWishlistAsync(userId);
                return View(wishlist);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Add(int productId)
            {
                var userId = _userManager.GetUserId(User);
                await _wishlistService.AddToWishlistAsync(userId, productId);
                return RedirectToAction("Index");
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Remove(int productId)
            {
                var userId = _userManager.GetUserId(User);
                await _wishlistService.RemoveFromWishlistAsync(userId, productId);
                return RedirectToAction("Index");
            }
        }
    }
