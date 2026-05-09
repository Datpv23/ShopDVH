using System.ComponentModel.DataAnnotations;

namespace ShopDVH.Models
{
    public class ShortComment
    {
        [Key]
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int VideoShortId { get; set; }

        // Tạm thời dùng tên ẩn danh cho nhanh, sau này Đạt có thể liên kết với bảng User
        public string UserName { get; set; } = "Khách ẩn danh";
    }
}