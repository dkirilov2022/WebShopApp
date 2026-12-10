using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShopApp.Data.Entities;
using WebShopApp.Infrastructure.Data;

namespace WebShopApp.Controllers;

[Authorize(Roles = "Administrator")]
public class StatisticsController : Controller
{
    private readonly ApplicationDbContext context;
    private readonly UserManager<ApplicationUser> userManager;

    public StatisticsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        this.context = context;
        this.userManager = userManager;
    }

    public async Task<IActionResult> Clients()
    {
        var clients = await this.userManager.GetUsersInRoleAsync("Client");

        return View(clients);
    }

    public async Task<IActionResult> Sales()
    {
        var orders = await this.context.Orders
            .Include(o => o.Product)
            .Include(o => o.User)
            .ToListAsync();

        return View(orders);
    }
}
