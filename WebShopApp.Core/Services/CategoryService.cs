using Microsoft.EntityFrameworkCore;
using WebShopApp.Core.Contracts;
using WebShopApp.Data.Entities;
using WebShopApp.Infrastructure.Data;

namespace WebShopApp.Core.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }
    public Category GetCategoryById(int categoryId)
    {
        return _context.Categories.Find(categoryId);
    }

    public List<Category> GetCategories()
    {
        List<Category> categories = _context.Categories.ToList();
        return categories;
    }

    public List<Product> GetProductByCategory(int categoryId)
    {
        return _context.Products
            .Where(x => x.CategoryId == categoryId).ToList();
    }
}
