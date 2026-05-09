using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopDVH.Data;
using ShopDVH.Models;
using System.Diagnostics;
using System.Linq; // Thêm thư viện này để dùng LINQ

namespace ShopDVH.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Đã cập nhật hàm Index để nhận tham số lọc
        public async Task<IActionResult> Index(string searchString, int? categoryId, string sortOrder)
        {
            // 1. Lấy Query cơ bản (Bao gồm luôn cả thông tin Category)
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            // 2. TÌM KIẾM
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.Name.Contains(searchString) || p.Description.Contains(searchString));
            }

            // 3. LỌC THEO DANH MỤC
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            // 4. SẮP XẾP
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => (p.Price - (p.Price * p.DiscountPercent / 100m))), // Giá thấp đến cao
                "price_desc" => query.OrderByDescending(p => (p.Price - (p.Price * p.DiscountPercent / 100m))), // Giá cao đến thấp
                "hot_sale" => query.OrderByDescending(p => p.DiscountPercent), // Khuyến mãi HOT (Giảm nhiều nhất lên đầu)
                _ => query.OrderByDescending(p => p.Id) // Mặc định: Mới nhất
            };

            // 5. Truyền dữ liệu ra View
            var products = await query.ToListAsync();

            ViewBag.Categories = await _context.Categories.ToListAsync(); // Load menu bên trái
            ViewBag.Banners = await _context.Banners.ToListAsync(); // Load banner

            // Giữ lại trạng thái bộ lọc
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentSearch = searchString;

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        // --- API GỢI Ý TÌM KIẾM (LIVE SEARCH) ---
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>()); // Trả về mảng rỗng nếu chưa gõ gì

            var products = await _context.Products
                .Where(p => p.Name.Contains(query) || p.Description.Contains(query))
                .Take(5) // Chỉ lấy tối đa 5 kết quả gợi ý cho nhẹ
                .Select(p => new {
                    id = p.Id,
                    name = p.Name,
                    imageUrl = p.ImageUrl,
                    price = p.Price,
                    discountPercent = p.DiscountPercent,
                    // Tính luôn giá cuối trả về cho tiện
                    finalPrice = p.Price - (p.Price * p.DiscountPercent / 100m)
                })
                .ToListAsync();

            return Json(products);
        }
    }
}