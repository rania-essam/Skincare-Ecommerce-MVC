using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecommerce.DAL.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        public string? LongDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        [Required]
        public int? StockQuantity { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Required]
        [StringLength(100)]
        public string? Brand { get; set; } = string.Empty;


        [Required]
        public SkinType? SkinType { get; set; }


        public string? CategorySlug { get; set; } = string.Empty;

        public string ImageEmoji { get; set; }

        public string ImageBg { get; set; }

        public string? ImagePath { get; set; }
        public bool IsBestseller { get; set; }
        public bool IsNew { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public Cateogry cateogry { get; set; }=new Cateogry();

        public int CateogryId { get; set; }
        public List<string> Ingredients { get; set; } = new();

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }

    }



    public enum SkinType
    {
        Normal,
        Dry,
        Oily,
        Combination,
        Sensitive,
        All
    }

 
    }


