using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface IOrderService
    {

        Task<int> CreateOrderAsync(string userId);

        Task<Order?> GetOrderByIdAsync(int orderId, string userId);

    }
}
