using Ecommerce.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface IWishlistService
    {
        Task AddToWishlistAsync(string userId, int productId);
        Task RemoveFromWishlistAsync(string userId, int productId);
        Task<List<GetProductDto>> GetWishlistAsync(string userId);
    }
}
