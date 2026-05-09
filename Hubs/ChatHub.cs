using Microsoft.AspNetCore.SignalR;
using ShopDVH.Data;
using ShopDVH.Models;
using System.Security.Claims;

namespace ShopDVH.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Khách nhắn cho Admin
        public async Task SendMessageToAdmin(string message)
        {
            var clientId = Context.ConnectionId;
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = Context.User?.Identity?.Name ?? "Khách vãng lai";

            var msg = new ChatMessage
            {
                UserId = userId,
                ConnectionId = clientId,
                SenderName = userName,
                Message = message,
                IsFromAdmin = false,
                Timestamp = DateTime.Now
            };
            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            await Clients.Group("Admins").SendAsync("ReceiveMessageFromClient", clientId, userName, message);
        }

        // 2. Admin trả lời Khách
        public async Task ReplyToClient(string clientId, string message)
        {
            // Truy tìm UserId gốc của khách thông qua cái clientId cũ
            var targetUser = _context.ChatMessages
                                     .FirstOrDefault(m => m.ConnectionId == clientId && m.UserId != null);

            var targetUserId = targetUser?.UserId;

            var msg = new ChatMessage
            {
                UserId = targetUserId,
                ConnectionId = clientId,
                SenderName = "Nhân viên ShopDVH",
                Message = message,
                IsFromAdmin = true,
                Timestamp = DateTime.Now
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            // CHIÊU CUỐI: Bắn thẳng tin nhắn vào "Phòng cá nhân" của Khách
            if (!string.IsNullOrEmpty(targetUserId))
            {
                // Thay vì dùng Clients.User hay lỗi, mình dùng Clients.Group siêu ổn định
                await Clients.Group(targetUserId).SendAsync("ReceiveMessage", "Nhân viên ShopDVH", message);
            }
            else
            {
                await Clients.Client(clientId).SendAsync("ReceiveMessage", "Nhân viên ShopDVH", message);
            }
        }

        // 3. Hệ thống tự động phân phòng khi ai đó mở Web
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            // Nếu là Khách đã đăng nhập -> Cấp cho 1 cái phòng chat cá nhân mang tên UserId
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            }

            // Nếu là Admin -> Kéo thêm vào phòng quản trị Admins
            if (Context.User != null && Context.User.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
            }

            await base.OnConnectedAsync();
        }
    }
}