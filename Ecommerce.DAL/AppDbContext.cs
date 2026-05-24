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


    }
}
