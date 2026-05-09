using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; // Phải có dòng này để dùng ToListAsync
using ShopDVH.Models;
using ShopDVH.Data; // Phải có dòng này để gọi ApplicationDbContext

namespace ShopDVH.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context; // 1. KHAI BÁO BIẾN DATABASE

        // 2. NÉM DATABASE VÀO CONSTRUCTOR
        public AdminController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context; // 3. GÁN GIÁ TRỊ
        }

        // --- HÀM CHAT CÓ LƯU LỊCH SỬ ---
        [HttpGet]
        public async Task<IActionResult> Chat()
        {
            // Lấy 50 tin nhắn gần nhất từ Database để hiện lại khi Admin mở trang
            var history = await _context.ChatMessages
                                        .OrderByDescending(m => m.Timestamp)
                                        .Take(50)
                                        .ToListAsync();

            history.Reverse(); // Đảo ngược để tin cũ lên trên, tin mới ở dưới

            // CHỈ ĐIỂM CHÍNH XÁC NƠI CHỨA FILE GIAO DIỆN KÈM THEO DỮ LIỆU LỊCH SỬ
            return View("~/Views/Account/Chat.cshtml", history);
        }

        // Hàm xóa User (giữ nguyên của Đạt)
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    TempData["Error"] = "Không thể xóa người dùng này.";
                }
                else
                {
                    TempData["Success"] = "Đã xóa tài khoản thành công!";
                }
            }
            return RedirectToAction("Dashboard", "Account");
        }
    }
}