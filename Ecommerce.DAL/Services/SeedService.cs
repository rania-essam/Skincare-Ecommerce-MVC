using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Services
{
    public class SeedService
    {
        public static async Task SeedDatabase(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var rolemanager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var usermanager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedService>>();

            try
            {
                // Ensure the database is ready 
                logger.LogInformation("Ensuring Database is Created .");
                await context.Database.EnsureCreatedAsync();

                //Adding Roles

                logger.LogInformation("Seeding Roles");
                await AddRoleAsync(rolemanager, "Admin");
                await AddRoleAsync(rolemanager, "User");

                //Adding admin user 
                logger.LogInformation("Seeding admin user.");
                var adminEmail = "admin@skinbyrania.com";

                if(await usermanager.FindByEmailAsync(adminEmail) == null)
                {
                    var adminUser = new ApplicationUser
                    {
                        FullName = "SkinbyRanon",
                        UserName=adminEmail,
                        NormalizedUserName = adminEmail.ToUpper(),
                        Email = adminEmail,
                        NormalizedEmail = adminEmail.ToUpper(),
                        EmailConfirmed = true,
                        SecurityStamp = Guid.NewGuid().ToString()
                    };

                    var result = await usermanager.CreateAsync(adminUser,"123$rrR");
                    if (result.Succeeded)
                    {
                        logger.LogInformation("Assigning Admin role to the admin user.");
                        await usermanager.AddToRoleAsync(adminUser, "Admin");

                    }
                    else
                    {
                        logger.LogError("Failed to create admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));

                    }
                }


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");

            }




        }


        public static async Task AddRoleAsync(RoleManager<IdentityRole> roleManager , string rolename)
        {
            if(!await roleManager.RoleExistsAsync(rolename))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(rolename));
                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to Create Role '{rolename}' : {string.Join(",",result.Errors.Select(e=>e.Description))}");
                }
            }
        }
    }
}
