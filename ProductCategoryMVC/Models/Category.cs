using System.ComponentModel.DataAnnotations;
namespace ProductCategoryMVC.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string? CategoryName { get; set; }
        // Navigation property - thuoc tinh dieu huong
        public ICollection<Product>? Products { get; set; }  //Hoac co the su dung List<Product> thay vi ICollection<Product>

    }
}
