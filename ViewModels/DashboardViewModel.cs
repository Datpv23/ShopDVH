using CloudinaryDotNet.Actions;
using ShopDVH.Models;
using System.Collections.Generic;

namespace ShopDVH.ViewModels
{
    public class DashboardViewModel
    {
        // Thông tin chung
        public ApplicationUser UserProfile { get; set; } = default!;

        // Dành cho Buyer (Người mua)
        public List<Order>? MyOrders { get; set; }

        // Dành cho Admin (Quản trị viên)
        public List<ApplicationUser>? AllUsers { get; set; }
        public List<Product>? AllProducts { get; set; }
        public List<decimal>? MonthlyRevenue { get; set; }
        public List<ShippingAddress> ShippingAddresses { get; set; } = new List<ShippingAddress>();

    }
}