using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Dtos.AdminDTOs
{
    public class OrderStatusChartDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
