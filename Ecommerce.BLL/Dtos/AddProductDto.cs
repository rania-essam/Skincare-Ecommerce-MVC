using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Dtos
{
    public class AddProductDto
    {

        public string Name { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public string? ImageURL { get; set; }

        public int StockQuantity { get; set; }

        public string Brand { get; set; }

        public SkinType SkinType { get; set; }

        public bool IsBestseller { get; set; }

        public bool IsNew { get; set; }

        public int CategoryId { get; set; }
    }
}
