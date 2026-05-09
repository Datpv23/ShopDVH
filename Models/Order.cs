using System.ComponentModel.DataAnnotations;

namespace ShopDVH.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string? ReceiverName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ShippingAddress { get; set; }
        public string Status { get; set; } = "Pending";
        public string? PaymentMethod { get; set; }

        public virtual ApplicationUser? User { get; set; }

        // Nhớ dòng này để liên kết sang OrderItem
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public string OrderCode { get; set; } = "";
    }
}