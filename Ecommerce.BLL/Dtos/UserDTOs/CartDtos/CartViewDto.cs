using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Dtos.UserDTOs.CartDtos
{
    public class CartViewDto
    {
       
            public int CartId { get; set; }
            public List<CartItemViewDto> Items { get; set; } = new();
            public decimal TotalPrice => Items.Sum(i => i.Price * i.Quantity);
        
      
    }



    public class CartItemViewDto
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
