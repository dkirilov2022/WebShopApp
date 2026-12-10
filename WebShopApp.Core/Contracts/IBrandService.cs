using WebShopApp.Data.Entities;

namespace WebShopApp.Core.Contracts;

public interface IBrandService
{
    Task<IEnumerable<Brand>> GetAllAsync();
}
