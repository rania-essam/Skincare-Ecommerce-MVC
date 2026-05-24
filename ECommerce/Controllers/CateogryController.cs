using Ecommerce.BLL.Services;
using Ecommerce.DAL;
using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.PL.Controllers
{
    public class CateogryController : Controller
    {
        //CateogryService _cateogryService;
        //private readonly AppDbContext _context;
        //public CateogryController(CateogryService cateogryService, AppDbContext context)
        //{
        //    _cateogryService = cateogryService;
        //    _context = context;

        //}

        private static List<Product> GetAllProducts()
        {
            return new List<Product>
            {
        
// ── Skin Care Section ──
new Product {
    Id = 1, Name = "Rose Hip Glow Serum",
    Price = 42.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/1.jpg", // المسار الصحيح للعرض
    IsBestseller = true, Rating = 4.8, ReviewCount = 312,
    Description = "Brightening vitamin C & rosehip oil"
},
new Product {
    Id = 2, Name = "Calendula Moisture Cream",
    Price = 38.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/2.jpg",
    Rating = 4.7, ReviewCount = 205,
    Description = "Deep hydration for sensitive skin"
},
new Product {
    Id = 3, Name = "Clay Detox Mask",
    Price = 29.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/3.jpg",
    Rating = 4.5, ReviewCount = 178,
    Description = "Kaolin clay & activated charcoal"
},
new Product {
    Id = 4, Name = "Hyaluronic Toner",
    Price = 24.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/4.jfif", // حسب الصورة اللي عندك في الفولدر
    IsNew = true, Rating = 4.6, ReviewCount = 94,
    Description = "Plumping mist with green tea extract"
},
new Product {
    Id = 5, Name = "SPF 40 Tinted Balm",
    Price = 34.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/5.jpg",
    IsNew = true, Rating = 4.4, ReviewCount = 67,
    Description = "Mineral sun protection, natural finish"
},
new Product {
    Id = 6, Name = "Retinol Night Repair",
    Price = 55.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/6.jpg",
    IsBestseller = true, Rating = 4.9, ReviewCount = 421,
    Description = "Plant-based retinol, overnight renewal"
},

// ── إضافة منتجات جديدة للاستفادة من باقي الصور (7-15) ──
new Product {
    Id = 7, Name = "Organic Cleansing Oil",
    Price = 22.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/8.jpg",
    Rating = 4.6, ReviewCount = 150,
    Description = "Deeply cleanses without stripping moisture"
},
new Product {
    Id = 8, Name = "Exfoliating Fruit Enzyme",
    Price = 31.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/9.jpg",
    IsNew = true, Rating = 4.7, ReviewCount = 88,
    Description = "Natural enzymes for a smoother texture"
},
new Product {
    Id = 9, Name = "Vitamin E Lip Treatment",
    Price = 15.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/10.jpg",
    Rating = 4.8, ReviewCount = 530,
    Description = "Soothing balm for dry, cracked lips"
},
new Product {
    Id = 10, Name = "Botany Face Mist",
    Price = 19.00m, CategorySlug = "skin",
    ImageUrl = "/Images/SkinCare/11.jpg",
    Rating = 4.5, ReviewCount = 112,
    Description = "Refreshing herbal mist for instant glow"
    },
                // ── Body Care ──
 // ── Body Care Extension ──
new Product {
    Id = 25, Name = "Eucalyptus Shower Gel",
    Price = 19.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/6.jfif",
    Rating = 4.6, ReviewCount = 215,
    Description = "Invigorating aromatherapy for your morning routine"
},
new Product {
    Id = 26, Name = "Vanilla Bean Body Butter",
    Price = 36.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/8.jfif",
    IsBestseller = true, Rating = 4.9, ReviewCount = 540,
    Description = "Creamy, gourmand hydration for dry winter skin"
},
new Product {
    Id = 27, Name = "Lemongrass Foot Cream",
    Price = 16.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/9.jfif",
    Rating = 4.5, ReviewCount = 112,
    Description = "Softens rough heels and tired feet"
},
new Product {
    Id = 28, Name = "Sweet Almond Massage Oil",
    Price = 28.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/10.jfif",
    Rating = 4.7, ReviewCount = 190,
    Description = "Relaxing oil for professional or home massage"
},
new Product {
    Id = 29, Name = "Matcha Green Tea Scrub",
    Price = 26.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/11.jfif",
    IsNew = true, Rating = 4.8, ReviewCount = 76,
    Description = "Antioxidant-rich exfoliation for smooth skin"
},
new Product {
    Id = 30, Name = "Oatmeal Soothing Lotion",
    Price = 23.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/12.jfif",
    Rating = 4.7, ReviewCount = 203,
    Description = "Dermatologist-tested for eczema-prone skin"
},
new Product {
    Id = 31, Name = "Vitamin C Body Serum",
    Price = 39.00m, CategorySlug = "body",
    ImageUrl = "/Images/BodyCare/14.jfif",
    IsNew = true, Rating = 4.6, ReviewCount = 45,
    Description = "Brightens and evens out body skin tone"
},

                // ── Hair Care ──
        // ── Hair Care Extension ──
new Product {
    Id = 15, Name = "Tea Tree Purifying Shampoo",
    Price = 26.00m, CategorySlug = "hair",
    ImageUrl = "/Images/HairCare/5.jpg",
    Rating = 4.5, ReviewCount = 132,
    Description = "Balances scalp oil and removes buildup"
},
new Product {
    Id = 16, Name = "Coconut Milk Leave-in",
    Price = 22.00m, CategorySlug = "hair",
    ImageUrl = "/Images/HairCare/6.jpg",
    IsNew = true, Rating = 4.7, ReviewCount = 85,
    Description = "Daily detangler for effortless styling"
},
new Product {
    Id = 17, Name = "Biotin Growth Serum",
    Price = 45.00m, CategorySlug = "hair",
    ImageUrl = "/Images/HairCare/7.jpg",
    IsBestseller = true, Rating = 4.9, ReviewCount = 310,
    Description = "Concentrated formula for thicker, fuller hair"
},
new Product {
    Id = 18, Name = "Bamboo Charcoal Scrub",
    Price = 29.00m, CategorySlug = "hair",
    ImageUrl = "/Images/HairCare/8.jpg",
    Rating = 4.6, ReviewCount = 94,
    Description = "Exfoliating treatment for a healthy scalp"
},
new Product {
    Id = 19, Name = "Marula Oil Shine Spray",
    Price = 24.00m, CategorySlug = "hair",
    ImageUrl = "/Images/HairCare/9.jpg",
    Rating = 4.4, ReviewCount = 67,
    Description = "Instant gloss and heat protection"
},
new Product {
    Id = 20, Name = "Hibiscus Color Care",
    Price = 32.00m, CategorySlug = "hair",
    ImageUrl = "/Images/HairCare/10.jpg",
    IsNew = true, Rating = 4.8, ReviewCount = 120,
    Description = "Protects dyed hair from fading and UV damage"
}

        };
            }



        [HttpGet]
        // /Cateogry/CategoryInfo
        public IActionResult CategoryInfo(string category)
        {

            var all = GetAllProducts();

            string slug = category.ToLower().Replace("care", "");

            var filtered = all.Where(p =>
                p.CategorySlug.Equals(slug, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (!filtered.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            return View(filtered);
        }


    }
}
