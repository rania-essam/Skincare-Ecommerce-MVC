using Ecommerce.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.PL.ViewModels.ProductVMs
{
    public class EditProductViewModel
    {


        public int ProductId { get; set; }
        public int CategoryId { get; set; }   // ← جديد


        [Required(ErrorMessage = "Please enter the product name.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter a price.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Please enter available stock.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock can't be negative.")]
        public int StockQuantity { get; set; }

        public string Brand { get; set; }

        public SkinType SkinType { get; set; }

        public string ExistingImageUrl { get; set; }

        public IFormFile? Image { get; set; }

    }
}
