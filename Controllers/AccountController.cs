using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using ShopDVH.Data;
using ShopDVH.Models;
using ShopDVH.ViewModels;

namespace ShopDVH.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            var vm = new DashboardViewModel { UserProfile = user! };

            if (User.IsInRole("Admin"))
            {
                // 1. LẤY DANH SÁCH USER VÀ ROLE
                var users = await _context.Users.ToListAsync();
                foreach (var u in users)
                {
                    var roles = await _userManager.GetRolesAsync(u);
                    u.Role = roles.FirstOrDefault() ?? "Khách hàng";
                }
                vm.AllUsers = users;
                vm.AllProducts = await _context.Products.Include(p => p.Category).ToListAsync();

                // 2. TÍNH TOÁN DOANH THU THẬT
                int currentYear = DateTime.Now.Year;
                var ordersThisYear = await _context.Orders
                    .Where(o => o.OrderDate.Year == currentYear && o.Status == "Delivered")
                    .ToListAsync();

                var monthlyRevenue = new List<decimal>(new decimal[12]);
                foreach (var order in ordersThisYear)
                {
                    int monthIndex = order.OrderDate.Month - 1;
                    monthlyRevenue[monthIndex] += order.TotalAmount;
                }
                vm.MonthlyRevenue = monthlyRevenue;
            }
            else
            {
                vm.MyOrders = await _context.Orders
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();

                vm.ShippingAddresses = await _context.ShippingAddresses
                    .Where(a => a.UserId == userId)
                    .ToListAsync();
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddAddress(ShippingAddress model, string street, string ward, string city)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            model.UserId = userId;

            if (string.IsNullOrEmpty(model.AddressDetail))
            {
                model.AddressDetail = $"{street}, {ward}, {city}";
            }

            if (!_context.ShippingAddresses.Any(a => a.UserId == userId) || model.IsDefault)
            {
                var defaults = await _context.ShippingAddresses
                                             .Where(a => a.UserId == userId && a.IsDefault)
                                             .ToListAsync();
                foreach (var d in defaults) d.IsDefault = false;
                model.IsDefault = true;
            }

            _context.ShippingAddresses.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var address = await _context.ShippingAddresses.FindAsync(id);
            if (address != null)
            {
                _context.ShippingAddresses.Remove(address);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses = await _context.ShippingAddresses
                                          .Where(a => a.UserId == userId)
                                          .ToListAsync();

            foreach (var addr in addresses)
            {
                addr.IsDefault = (addr.Id == id);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = "Approved";

                var notif = new Notification
                {
                    UserId = order.UserId,
                    Title = "Đơn hàng đã được duyệt",
                    Message = $"Đơn hàng #{order.Id} của bạn đã được xác nhận và đang đóng gói!",
                    Url = "/Account/Orders",
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notif);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Orders");
        }

        public async Task<IActionResult> Notifications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notifs = await _context.Notifications
                .Where(n => n.UserId == userId || n.UserId == null)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            ViewBag.Products = await _context.Products.ToListAsync();
            return View(notifs);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SendBroadcast(string title, string message, int[] selectedProductIds)
        {
            string productLinks = "";
            if (selectedProductIds != null && selectedProductIds.Length > 0)
            {
                productLinks = string.Join(",", selectedProductIds);
            }

            var notif = new Notification
            {
                Title = title,
                Message = message,
                Url = productLinks,
                UserId = null,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _context.Notifications.Add(notif);
            await _context.SaveChangesAsync();

            return RedirectToAction("Notifications");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var notif = await _context.Notifications.FindAsync(id);
            if (notif != null)
            {
                _context.Notifications.Remove(notif);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Notifications");
        }

        [Authorize]
        public async Task<IActionResult> Orders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Order> orders;

            if (User.IsInRole("Admin"))
            {
                orders = await _context.Orders
                    .Include(o => o.User)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            else
            {
                orders = await _context.Orders
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }

            return View(orders);
        }

        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.IsInRole("Admin") && order.UserId != userId) return Forbid();

            return View(order);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(int id, string newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = newStatus;

            string msg = newStatus switch
            {
                "Confirmed" => $"Đơn hàng #{order.OrderCode} đã được Shop xác nhận.",
                "Shipping" => $"Đơn hàng #{order.OrderCode} đang được giao đến bạn.",
                "Delivered" => $"Đơn hàng #{order.OrderCode} đã giao thành công. Cảm ơn bạn!",
                "Cancelled" => $"Đơn hàng #{order.OrderCode} đã bị hủy. Vui lòng liên hệ Shop.",
                _ => $"Đơn hàng #{order.OrderCode} đã cập nhật trạng thái: {newStatus}"
            };

            _context.Notifications.Add(new Notification
            {
                UserId = order.UserId,
                Title = "Cập nhật đơn hàng",
                Message = msg,
                CreatedAt = DateTime.Now,
                Url = "/Account/Orders"
            });

            await _context.SaveChangesAsync();
            return RedirectToAction("Orders");
        }
    }
}