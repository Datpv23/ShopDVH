using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace ShopDVH.Models // Hoặc namespace theo thư mục bạn đặt
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Vì mình chỉ làm đồ án, không cần gửi mail thật nên chỉ cần trả về "đã xong"
            return Task.CompletedTask;
        }
    }
}