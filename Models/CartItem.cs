using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDVH.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        public int Quantity { get; set; }

        // --- THÊM DÒNG NÀY ĐỂ FIX LỖI 'Total' ---
        [NotMapped] // Không tạo cột này trong DB, chỉ dùng để tính toán trên Web
        public decimal Total => (Product != null) ? Product.Price * Quantity : 0;
        //public string ProductName { get; set; } = string.Empty; // Thêm trường này
        //public decimal Price { get; set; } // Thêm trường này
    }
}