using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDVH.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        // GIÁ GỐC BAN ĐẦU
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // MỚI: Phần trăm giảm giá (VD: 58)
        public int DiscountPercent { get; set; }

        // MỚI: Tự động tính giá sau khi giảm (Không lưu vào DB)
        [NotMapped]
        public decimal FinalPrice => Price - (Price * DiscountPercent / 100m);

        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int StockQuantity { get; set; }

        // Khóa ngoại liên kết danh mục
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        // Khóa ngoại người bán
        public string? SellerId { get; set; }
        [ForeignKey("SellerId")]
        public ApplicationUser? Seller { get; set; }
    }
}