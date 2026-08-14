using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.IRepositaries
{
    public interface IWishlistRepository : IGenericRepo<WishlistItem>
    {

        Task<List<WishlistItem>> GetByUserIdAsync(string userId);
        Task<WishlistItem?> GetByUserAndProductAsync(string userId, int productId);



    }
}
