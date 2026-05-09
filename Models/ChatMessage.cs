using System.ComponentModel.DataAnnotations;

namespace ShopDVH.Models
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }
        public string? UserId { get; set; }     // ID của khách (nếu đã đăng nhập)
        public string? ConnectionId { get; set; } // ID kết nối (dành cho khách vãng lai)
        public string SenderName { get; set; } = default!;
        public string Message { get; set; } = default!;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsFromAdmin { get; set; } // Để phân biệt ai nhắn
    }
}