using Ecommerce.BLL.Dtos;

using Ecommerce.BLL.Dtos.AdminDTOs;
using Ecommerce.BLL.IServices;
using Ecommerce.DAL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {

        private readonly AppDbContext _context;

        public AdminDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AdminDashboardDto> GetDashboardDataAsync()
        {


            var sevenDaysAgo = DateTime.Today.AddDays(-6);

            var salesData = await _context.Orders
                .Where(o =>
                    o.CreatedAt >= sevenDaysAgo &&
                    o.OrderStatus != "Cancelled")
                .ToListAsync();

            var salesChart = salesData
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new SalesChartDto
                {
                    Date = g.Key.ToString("dd/MM"),
                    Sales = g.Sum(o => o.TotalPrice)
                })
                .OrderBy(x => x.Date)
                .ToList();







            var dashboard = new AdminDashboardDto
            {
                TotalProducts = await _context.Products.CountAsync(),

                TotalOrders = await _context.Orders.CountAsync(),

                TotalCustomers = await _context.Users.CountAsync(),

                TotalSales = await _context.Orders
                    .Where(o => o.OrderStatus != "Cancelled")
                    .SumAsync(o => (decimal?)o.TotalPrice) ?? 0,

                RecentOrders = await _context.Orders
    .OrderByDescending(o => o.CreatedAt)
    .Take(5)
    .Select(o => new RecentOrderDto
    {
        OrderId = o.Id,
        CustomerName = o.User.FullName,
        TotalPrice = o.TotalPrice,
        Status = o.OrderStatus,
        CreatedAt = o.CreatedAt
    })
    .ToListAsync()
    ,
                SalesChart = salesChart,


                OrderStatusChart = await _context.Orders
    .GroupBy(o => o.OrderStatus)
    .Select(g => new OrderStatusChartDto
    {
        Status = g.Key,
        Count = g.Count()
    })
    .ToListAsync()
            };



            // Order Status Chart

            return dashboard;
        }
    }
}
