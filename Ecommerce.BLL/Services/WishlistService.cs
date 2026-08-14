using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class WishlistService :IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepo;



        public WishlistService(IWishlistRepository wishlistRepo)
        {
            _wishlistRepo = wishlistRepo;
        }



        public async Task AddToWishlistAsync(string userId, int productId)
        {
            var existing = await _wishlistRepo.GetByUserAndProductAsync(userId, productId);

            if (existing != null)
            {
                return;
            }

            var item = new WishlistItem
            {
                UserId = userId,
                ProductId = productId
            };

            await _wishlistRepo.AddAsync(item);
            await _wishlistRepo.SaveChangesAsync();
        }


        public async Task RemoveFromWishlistAsync(string userId, int productId)
        {
            var existing = await _wishlistRepo.GetByUserAndProductAsync(userId, productId);

            if (existing == null) return;

            await _wishlistRepo.DeleteAsync(existing.Id);
            await _wishlistRepo.SaveChangesAsync();
        }

        public async Task<List<GetProductDto>> GetWishlistAsync(string userId)
        {
            var items = await _wishlistRepo.GetByUserIdAsync(userId);

            return items.Select(w => new GetProductDto
            {
                Id = w.Product.Id,
                Name = w.Product.Name,
                Price = w.Product.Price,
                Description = w.Product.Description,
                StockQuantity = w.Product.StockQuantity,
                Brand = w.Product.Brand,
                SkinType = w.Product.SkinType,
                ImageUrl = w.Product.ImageUrl,
                IsBestseller = w.Product.IsBestseller,
                IsNew = w.Product.IsNew,
                Rating = w.Product.Rating,
                ReviewCount = w.Product.ReviewCount
            }).ToList();
        }
    }


}