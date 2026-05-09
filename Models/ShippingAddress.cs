namespace ShopDVH.Models
{
    public class ShippingAddress
    {
        public int Id { get; set; }
        public string UserId { get; set; } // Liên kết với tài khoản
        //public string ReceiverName { get; set; } // Tên người nhận
        public string PhoneNumber { get; set; }  // SĐT người nhận
        public string AddressDetail { get; set; } // Địa chỉ cụ thể
        public bool IsDefault { get; set; } // Địa chỉ mặc định (ưu tiên khi đặt hàng)

        public virtual ApplicationUser User { get; set; }
        //public string FullName { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
    }
}