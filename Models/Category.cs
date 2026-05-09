using System.ComponentModel.DataAnnotations;
namespace ShopDVH.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        // MỚI: Thêm icon để hiển thị ngoài giao diện (VD: "fas fa-mobile-alt")
        public string? IconClass { get; set; }

        public List<Product>? Products { get; set; }
    }
}