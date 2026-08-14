using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.IRepositaries
{
    public interface ICartRepository : IGenericRepo<Cart>
    {
        Task<Cart?> GetCartByUserIdAsync(string userId);

    }
}
