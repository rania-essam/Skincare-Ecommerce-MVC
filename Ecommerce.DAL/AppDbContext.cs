using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {

        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            base.OnModelCreating(modelBuilder);

            // seeding products data 
            modelBuilder.Entity<Cateogry>().HasData(
                            new Cateogry
                            {
                                Id = 1,
                                Name = "Skin Care",
                                Description = "Premium organic skincare products",
                                ImageUrl = "~/Images/Categories/skincare.jpg"
                            },
                            new Cateogry
                            {
                                Id = 2,
                                Name = "Body Care",
                                Description = "Nourishing body lotions and scrubs",
                                ImageUrl = "~/Images/Categories/bodycare.jpg"
                            },
                            new Cateogry
                            {
                                Id = 3,
                                Name = "Hair Care",
                                Description = "Natural haircare and oils",
                                ImageUrl = "~/Images/Categories/haircare.jpg"
                            }
                        );


            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Rose Hip Glow Serum",
                    Description = "Brightening vitamin C & rosehip oil",
                    Price = 42.00m,
                    StockQuantity = 50,
                    ImageUrl = "/Images/SkinCare/1.jpg",
                    Brand = "Botany",
                    SkinType = SkinType.All,
                    CategorySlug = "skin",
                    ImageEmoji = "✨",
                    ImageBg = "#FFFDF9",
                    IsBestseller = true,
                    IsNew = false,
                    Rating = 4.8,
                    ReviewCount = 312,
                    CateogryId = 1,
                    IsAvailable = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Calendula Moisture Cream",
                    Description = "Deep hydration for sensitive skin",
                    Price = 38.00m,
                    StockQuantity = 40,
                    ImageUrl = "/Images/SkinCare/2.jpg",
                    Brand = "Botany",
                    SkinType = SkinType.Sensitive,
                    CategorySlug = "skin",
                    ImageEmoji = "🌼",
                    ImageBg = "#F7F5F0",
                    IsBestseller = false,
                    IsNew = false,
                    Rating = 4.7,
                    ReviewCount = 205,
                    CateogryId = 1,
                    IsAvailable = true
                },


                new Product
                {
                    Id = 3,
                    Name = "Vanilla Bean Body Butter",
                    Description = "Creamy, gourmand hydration for dry winter skin",
                    Price = 36.00m,
                    StockQuantity = 30,
                    ImageUrl = "/Images/BodyCare/11.png",
                    Brand = "Botany",
                    SkinType = SkinType.Dry,
                    CategorySlug = "body",
                    ImageEmoji = "🍦",
                    ImageBg = "#FCFBF7",
                    IsBestseller = true,
                    IsNew = false,
                    Rating = 4.9,
                    ReviewCount = 540,
                    CateogryId = 2,
                    IsAvailable = true
                },

                new Product
                {
                    Id = 4,
                    Name = "Biotin Growth Serum",
                    Description = "Concentrated formula for thicker, fuller hair",
                    Price = 45.00m,
                    StockQuantity = 25,
                    ImageUrl = "/Images/HairCare/Natural hair oil for hair growth 💗.jfif",
                    Brand = "Botany",
                    SkinType = SkinType.All,
                    CategorySlug = "hair",
                    ImageEmoji = "🌿",
                    ImageBg = "#F4F7F4",
                    IsBestseller = true,
                    IsNew = true,
                    Rating = 4.9,
                    ReviewCount = 310,
                    CateogryId = 3,
                    IsAvailable = true
                }
            );

            modelBuilder.Entity<ApplicationUser>( user =>
            {
                user.HasKey(u => u.Id);
                user.Property(u => u.NormalizedUserName)
                    .HasMaxLength(50);


                user.Property(u => u.Email)
                    .IsRequired();


                modelBuilder.Entity<ApplicationUser>()
                            .HasOne(u => u.Cart)
                            .WithOne(c => c.User)
                            .HasForeignKey<Cart>(c => c.UserId)
                            .OnDelete(DeleteBehavior.Cascade);



                modelBuilder.Entity<ApplicationUser>()
                             .HasMany(u => u.Orders)
                             .WithOne(o => o.User)
                             .HasForeignKey(o => o.UserId)
                             .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<Cart>()
                            .HasMany(c => c.Items)
                            .WithOne(item => item.Cart)
                            .HasForeignKey(i=>i.CartId)
                            .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<Order>()
                            .HasMany(o => o.Items)
                            .WithOne(i => i.Order)
                            .HasForeignKey(i => i.OrderId);

                modelBuilder.Entity<CartItem>()
                            .HasOne(i=>i.Product)
                            .WithMany(p=>p.CartItems)
                            .HasForeignKey(i=>i.ProductId)
                            .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<OrderItem>()
                            .HasOne(i => i.Product)
                            .WithMany(p=>p.OrderItems)
                            .HasForeignKey(i => i.ProductId)
                            .OnDelete(DeleteBehavior.Cascade);


                modelBuilder.Entity<Product>()
    .Property(p => p.Ingredients)
    .HasConversion(
        v => string.Join(',', v),
        v => new List<string>(v.Split(',', StringSplitOptions.RemoveEmptyEntries))
    );


            }
            );

        

        }
       
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(@"Server=.;Database=E-CommerceStore;Trusted_Connection=True;TrustServerCertificate=True");
        //}


        public DbSet<ApplicationUser> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Cateogry> Categories { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<ContactMessage> ContactMessages { get; set; }

        public DbSet<WishlistItem> WishlistItems { get; set; }


    }
}
