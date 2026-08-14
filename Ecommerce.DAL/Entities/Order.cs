using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }

        public string OrderStatus { get; set; } = "Pending";

        public string  PaymentStatus { get; set; } = "Pending";


        public ICollection<OrderItem> Items { get; set; }
            = new List<OrderItem>();
    }
}
