using Ecommerce.BLL.Dtos.UserDTOs.CartDtos;
using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class CartService :ICartService
    {

        private readonly ICartRepository _cartRepo;
        private readonly IGenericRepo<CartItem> _cartItemRepo;


        public CartService(ICartRepository cartRepo, IGenericRepo<CartItem> cartItemRepo)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
        }


        public async Task AddToCartAsync(string userId, int productId, int quantity)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveChangesAsync();
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _cartItemRepo.AddAsync(newItem);
            }

            await _cartRepo.SaveChangesAsync();
        }


        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return;

            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null) return;

            await _cartItemRepo.DeleteAsync(item.Id);
            await _cartRepo.SaveChangesAsync();
        }

        public async Task UpdateQuantityAsync(string userId, int cartItemId, int quantity)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return;

            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null) return;

            item.Quantity = quantity;
            await _cartRepo.SaveChangesAsync();
        }

        public async Task<CartViewDto> GetCartAsync(string userId)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);

            if (cart == null)
            {
                return new CartViewDto();
            }

            return new CartViewDto
            {
                CartId = cart.Id,
                Items = cart.Items.Select(i => new CartItemViewDto
                {
                    CartItemId = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ImageUrl = i.Product.ImageUrl,
                    Price = i.Product.Price,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}
