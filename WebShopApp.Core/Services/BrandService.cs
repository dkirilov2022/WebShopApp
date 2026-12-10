using Microsoft.EntityFrameworkCore;
using WebShopApp.Core.Contracts;
using WebShopApp.Data.Entities;
using WebShopApp.Infrastructure.Data;

namespace WebShopApp.Core.Services;

public class BrandService : IBrandService
{
    private readonly ApplicationDbContext context;

    public BrandService(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IEnumerable<Brand>> GetAllAsync()
    {
        return await this.context.Brands.ToListAsync();
    }
}
