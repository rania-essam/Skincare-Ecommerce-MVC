namespace ECommerce.PL.ViewModels.ProductVMs
{
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string SkinType { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsBestseller { get; set; }
        public bool IsNew { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
    }
}
