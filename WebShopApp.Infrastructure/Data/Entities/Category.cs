using System.ComponentModel.DataAnnotations;

namespace WebShopApp.Data.Entities;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string CategoryName { get; set; } = null!;
    
    public virtual IEnumerable<Product> Products { get; set; } = new List<Product>();
}