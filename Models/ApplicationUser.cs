using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDVH.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public string? AvatarUrl { get; set; }
        // Để biết User này đóng vai trò gì: Admin, Seller, Buyer
        public string? RoleName { get; set; }
        public virtual ICollection<ShippingAddress> ShippingAddresses { get; set; }
        [NotMapped] // Khai báo này báo cho SQL Server biết là KHÔNG cần tạo cột này trong Database
        public string Role { get; set; }

    }
}