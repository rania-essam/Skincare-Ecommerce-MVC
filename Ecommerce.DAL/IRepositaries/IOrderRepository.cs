using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.IRepositaries
{
    public interface IOrderRepository : IGenericRepo<Order>
    {
        Task<Order?> GetOrderWithItemsAsync(int orderId, string userId);

    }
}
