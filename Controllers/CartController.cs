using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ShopDVH.Data;
using ShopDVH.Models;
using ShopDVH.ViewModels;
using System.Security.Claims;

namespace ShopDVH.Controllers
{
    [Authorize] // Yêu cầu đăng nhập cho toàn bộ Controller này
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. TRANG DANH SÁCH GIỎ HÀNG
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return View(cartItems);
        }

        // 2. API THÊM VÀO GIỎ
        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == id && c.UserId == userId);

            if (cartItem == null)
            {
                _context.CartItems.Add(new CartItem { ProductId = id, UserId = userId, Quantity = 1 });
            }
            else
            {
                cartItem.Quantity++;
            }

            await _context.SaveChangesAsync();
            var totalCount = await _context.CartItems.Where(c => c.UserId == userId).SumAsync(c => c.Quantity);
            return Json(new { success = true, count = totalCount });
        }

        // 3. TĂNG/GIẢM SỐ LƯỢNG
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int change)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem != null)
            {
                cartItem.Quantity += change;
                if (cartItem.Quantity <= 0) _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 4. XÓA KHỎI GIỎ
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 5. TRANG THANH TOÁN (GET)
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Lấy giỏ hàng (phải kèm theo Product để hiện tên/giá)
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any()) return RedirectToAction("Index");

            // 2. Lấy danh sách địa chỉ của User này
            var addresses = await _context.ShippingAddresses
                .Where(a => a.UserId == userId)
                .ToListAsync();

            // 3. Đưa vào ViewModel để truyền ra View
            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                Addresses = addresses,
                TotalAmount = cartItems.Sum(c => c.Quantity * (c.Product.Price * (100 - c.Product.DiscountPercent) / 100))
            };

            return View(viewModel);
        }

        // 6. XỬ LÝ ĐẶT HÀNG (POST)
        [HttpPost]
        public async Task<IActionResult> ProcessCheckout(CheckoutViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Lấy lại giỏ hàng và địa chỉ để xử lý
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            var address = await _context.ShippingAddresses.FindAsync(model.SelectedAddressId);

            if (address == null || !cartItems.Any())
            {
                return RedirectToAction("Checkout");
            }

            // Tính toán tổng tiền một lần nữa cho chuẩn
            decimal total = cartItems.Sum(c => c.Quantity * (c.Product.Price * (100 - c.Product.DiscountPercent) / 100));

            // A. Tạo đơn hàng (Order)
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                OrderCode = GenerateOrderCode(),
                TotalAmount = total,
                ReceiverName = address.ReceiverName, // Dùng đúng thuộc tính ReceiverName của bạn
                PhoneNumber = address.PhoneNumber,
                ShippingAddress = address.AddressDetail,
                PaymentMethod = model.PaymentMethod,
                Status = "Pending"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // Lưu để lấy được OrderId

            // B. Tạo chi tiết đơn hàng (OrderItem)
            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price * (100 - item.Product.DiscountPercent) / 100 // Lưu giá chốt lúc mua
                };
                _context.OrderItems.Add(orderItem);
            }

            // C. Tạo thông báo cho Admin
            var adminNotif = new Notification
            {
                Title = "ĐƠN HÀNG MỚI",
                Message = $"Khách hàng {address.ReceiverName} vừa đặt đơn hàng {order.OrderCode}.",
                CreatedAt = DateTime.Now,
                Url = "/Account/Orders"
            };
            _context.Notifications.Add(adminNotif);

            // D. Xóa giỏ hàng
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            // 🚀 ĐẶT XONG: Chuyển về trang "Đơn hàng của tôi"
            return RedirectToAction("Orders", "Account");
        }
        private string GenerateOrderCode()
        {
            // Tiền tố DVH của Đạt
            string prefix = "DVH";

            // Lấy ngày tháng năm hiện tại (Ví dụ: 08/05/2026 -> 260508)
            string datePart = DateTime.Now.ToString("yyMMdd");

            // Tạo 4 số ngẫu nhiên để tránh trùng lặp trong cùng một ngày
            string randomPart = new Random().Next(1000, 9999).ToString();

            return prefix + datePart + randomPart;
        }
    }
}