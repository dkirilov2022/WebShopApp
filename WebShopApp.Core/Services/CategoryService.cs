using Microsoft.EntityFrameworkCore;
using WebShopApp.Core.Contracts;
using WebShopApp.Data.Entities;
using WebShopApp.Infrastructure.Data;

namespace WebShopApp.Core.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext context;

    public CategoryService(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await this.context.Categories.ToListAsync();
    }
}
