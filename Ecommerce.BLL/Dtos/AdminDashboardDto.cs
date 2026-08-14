using Ecommerce.BLL.Dtos.AdminDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Dtos
{
    public class AdminDashboardDto
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TotalSales { get; set; }

        public List<RecentOrderDto> RecentOrders { get; set; } = new();

        public List<SalesChartDto> SalesChart { get; set; } = new();

        public List<OrderStatusChartDto> OrderStatusChart { get; set; } = new();
    }

    public class RecentOrderDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
