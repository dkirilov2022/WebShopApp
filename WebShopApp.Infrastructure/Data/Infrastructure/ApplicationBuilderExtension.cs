using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebShopApp.Data.Entities;
using WebShopApp.Infrastructure.Data;

namespace WebShopApp.Infrastructure.Data.Infrastructure;

public static class ApplicationBuilderExtension
{
    public static async Task<IApplicationBuilder> PrepareDatabase(this IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();

        var services = serviceScope.ServiceProvider;

        await RoleSeeder(services);
        await SeedAdministrator(services);
        await SeedCategories(services);
        await SeedBrands(services);

        return app;
    }

    private static async Task RoleSeeder(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roleNames = { "Administrator", "Client" };

        IdentityResult roleResult;

        foreach (var role in roleNames)
        {
            var roleExist = await roleManager.RoleExistsAsync(role);

            if (!roleExist)
            {
                roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdministrator(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await userManager.FindByNameAsync("admin") == null)
        {
            ApplicationUser user = new ApplicationUser();
            user.FirstName = "admin";
            user.LastName = "admin";
            user.UserName = "admin";
            user.Email = "admin@admin.com";
            user.Address = "Admin Address";
            user.PhoneNumber = "0888888888";

            var result = await userManager.CreateAsync(user, "Admin123456");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Administrator");
            }
        }
    }

    private static async Task SeedCategories(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { CategoryName = "Laptops" },
                new Category { CategoryName = "PCs" },
                new Category { CategoryName = "Monitors" },
                new Category { CategoryName = "Keyboards" },
                new Category { CategoryName = "Mice" },
                new Category { CategoryName = "Headphones" });

            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedBrands(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        if (!await context.Brands.AnyAsync())
        {
            context.Brands.AddRange(
                new Brand { BrandName = "Apple" },
                new Brand { BrandName = "Samsung" },
                new Brand { BrandName = "Lenovo" },
                new Brand { BrandName = "HP" },
                new Brand { BrandName = "Asus" },
                new Brand { BrandName = "Sony" });

            await context.SaveChangesAsync();
        }
    }
}
