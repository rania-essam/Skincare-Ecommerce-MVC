using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.PL.ViewModels.ProductVMs
{
    public class CreateProductViewModel
    {
        [Required(ErrorMessage = "Product Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }

        public string Brand { get; set; } = string.Empty;
        public SkinType SkinType { get; set; } = SkinType.Normal;

        [Required(ErrorMessage = "Stock Quantity is required")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Please select a product image")]
        public IFormFile Image { get; set; }

        public bool IsBestseller { get; set; }
        public bool IsNew { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem>? Categoriesdropdown { get; set; }
    }
}

