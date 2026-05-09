using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopDVH.Data;
using ShopDVH.Services;
using System.Text;

namespace ShopDVH.Controllers
{
    public class ChatController : Controller
    {
        private readonly GeminiAIService _aiService;
        private readonly ApplicationDbContext _context;

        public ChatController(GeminiAIService aiService, ApplicationDbContext context)
        {
            _aiService = aiService;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return Json(new { reply = "Bạn chưa nhập gì cả!" });
            }

            // Lấy danh sách sản phẩm để làm bí kíp bán hàng
            var products = await _context.Products.Take(20).ToListAsync();

            StringBuilder contextData = new StringBuilder();
            contextData.AppendLine("THÔNG TIN CÁC SẢN PHẨM ĐANG BÁN TẠI SHOP:");
            foreach (var p in products)
            {
                // Bơm thông tin giá sale chi tiết cho AI
                if (p.DiscountPercent > 0)
                {
                    contextData.AppendLine($"- Tên SP: {p.Name} | Giá gốc: {p.Price:N0} VNĐ | ĐANG SALE CHỈ CÒN: {p.FinalPrice:N0} VNĐ (Giảm {p.DiscountPercent}%)");
                }
                else
                {
                    contextData.AppendLine($"- Tên SP: {p.Name} | Giá bán: {p.Price:N0} VNĐ (Không có giảm giá)");
                }
            }

            // Truyền câu hỏi của khách và dữ liệu Shop vào cho AI "Biết tuốt" xử lý
            // LƯU Ý TẠI ĐÂY: KHÔNG LƯU LỊCH SỬ VÀO DATABASE
            string aiResponse = await _aiService.GetAIResponse(userMessage, contextData.ToString());

            return Json(new { reply = aiResponse });
        }
    }
}