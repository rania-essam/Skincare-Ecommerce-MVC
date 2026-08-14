using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class OrderService : IOrderService
    {

        private readonly ICartRepository _cartRepo;
        //   private readonly IGenericRepo<Order> _orderRepo;

        private readonly IOrderRepository _orderRepo;
        private readonly IGenericRepo<OrderItem> _orderItemRepo;

        public OrderService(
            ICartRepository cartRepo,
            IOrderRepository orderRepo,
        IGenericRepo<OrderItem> orderItemRepo)
        {
            _cartRepo = cartRepo;
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
        }

        public async Task<int> CreateOrderAsync(string userId)


        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);

            if (cart == null || cart.Items == null || !cart.Items.Any())
            {
                throw new InvalidOperationException("Cart is empty.");
            }

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                OrderStatus = "Pending",
                PaymentStatus = "Pending",
                TotalPrice = 0
            };

            await _orderRepo.AddAsync(order);

            await _orderRepo.SaveChangesAsync();

            decimal totalPrice = 0;

            foreach (var cartItem in cart.Items)
            {
                var price = cartItem.Product.Price;

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = price
                };

                totalPrice += price * cartItem.Quantity;

                await _orderItemRepo.AddAsync(orderItem);
            }

            order.TotalPrice = totalPrice;

            await _orderRepo.SaveChangesAsync();

            return order.Id;
        }


        public async Task<Order?> GetOrderByIdAsync(int orderId, string userId)
        {

            return await _orderRepo.GetOrderWithItemsAsync(
                orderId,
                userId);
        }


    }
}
