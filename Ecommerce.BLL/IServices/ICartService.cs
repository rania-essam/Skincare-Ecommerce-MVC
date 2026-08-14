using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.BLL.Dtos.UserDTOs.CartDtos;

namespace Ecommerce.BLL.IServices
{
    public interface ICartService
    {
        Task AddToCartAsync(string userId, int productId, int quantity);
        Task RemoveFromCartAsync(string userId, int cartItemId);
        Task<CartViewDto> GetCartAsync(string userId);
        Task UpdateQuantityAsync(string userId, int cartItemId, int quantity);
    }
}
