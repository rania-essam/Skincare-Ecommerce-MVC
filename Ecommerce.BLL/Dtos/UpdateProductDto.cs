using Ecommerce.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecommerce.BLL.Dtos
{
    public class UpdateProductDto
    {

        [Required]
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

    
        public int StockQuantity { get; set; }

     
        public string? ImageUrl { get; set; }

        public string Brand { get; set; } = string.Empty;

        public SkinType SkinType { get; set; }

    }
}
