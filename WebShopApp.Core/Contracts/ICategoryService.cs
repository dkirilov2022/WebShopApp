using WebShopApp.Data.Entities;

namespace WebShopApp.Core.Contracts;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllAsync();
}
