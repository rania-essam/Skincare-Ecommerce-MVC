using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class OrderRepository :  GenericRepo<Order> , IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }


        public async Task<Order?> GetOrderWithItemsAsync(  int orderId,string userId)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId &&
                    o.UserId == userId);
        }



    }
}
