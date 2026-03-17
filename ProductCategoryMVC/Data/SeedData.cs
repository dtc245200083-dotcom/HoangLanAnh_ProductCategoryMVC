
using ProductCategoryMVC.Models;
namespace ProductCategoryMVC.Data
{
    public class SeedData
    {
        // Gia lap csdl voi 2 category
        public static List<Category> Categories = new List<Category>
        {
            new Category { CategoryId = 1, CategoryName = "Dien thoai" },
            new Category { CategoryId = 2, CategoryName = "Laptop" }
        };
        public static List<Product> Products = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "iPhone 13", ProductPrice = 999.99m, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "Samsung Galaxy S21", ProductPrice = 899.99m, CategoryId = 1 },
            new Product { ProductId = 3, ProductName = "MacBook Pro", ProductPrice = 1999.99m, CategoryId = 2 },
            new Product { ProductId = 4, ProductName = "Dell XPS 13", ProductPrice = 1499.99m, CategoryId = 2 }
        };
    }
}
