using ShopDVH.Models;

namespace ShopDVH.ViewModels
{
    public class CheckoutViewModel
    {
        public List<CartItem> CartItems { get; set; } = new();
        public List<ShippingAddress> Addresses { get; set; } = new();
        public decimal TotalAmount { get; set; }

        // Các trường để nhận dữ liệu từ Form
        public int SelectedAddressId { get; set; }
        public string PaymentMethod { get; set; } = "COD";
    }
}