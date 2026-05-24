using Ecommerce.BLL.IServices;
using Ecommerce.BLL.Services;
using Ecommerce.DAL;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Ecommerce.DAL.Repositaries;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
          
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            #region DbContext 

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            // options.LogToConsole 
            // there is more options to know
            );

            // coneeccting identity with database
            // important part of identity configration to enable you work with roles + dealing with db

            #endregion


            #region Identity Configration

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
                option =>
                {
                    option.Password.RequireDigit = true;
                    option.Password.RequiredLength = 8;
                    option.Password.RequireUppercase = true;
                    option.Password.RequireNonAlphanumeric = true;
                }
                ).AddEntityFrameworkStores<AppDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders()
                ;

         

            #endregion


            #region  RegisterReposinDIContainer

            // GenericRepo IN DI Container

            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped<IUserRepo, UserRepo>();
            builder.Services.AddScoped<IProductRepo, ProductRepo>();
            builder.Services.AddScoped<ICateogryRepo, CateogryRepo>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();

            #endregion

            #region registerServicesInDIContainer
            
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICateogryService, CateogryService>();
            builder.Services.AddScoped<ICartService, CartService>();

            #endregion


            builder.Services.AddScoped<RoleSeeder>(); // Register Role Seeder


            var app = builder.Build();


            
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Seed roles when the application starts
            using (var scope = app.Services.CreateScope())
            {
                var roleSeeder = scope.ServiceProvider.GetRequiredService<RoleSeeder>();
                await roleSeeder.SeedRolesAsync();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
