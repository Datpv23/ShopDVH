using System.Text;
using System.Text.Json;

namespace ShopDVH.Services
{
    public class GeminiAIService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public GeminiAIService(IConfiguration config, HttpClient httpClient)
        {
            _apiKey = config["Gemini:ApiKey"]?.Trim() ?? "AIzaSyC3zsde17aUNlc8MozgkEouXPKV0Zd2SrY";
            _httpClient = httpClient;
        }

        public async Task<string> GetAIResponse(string userMessage, string contextData)
        {
            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

                // BÍ KÍP PROMPT MỚI: Dạy AI làm trợ lý "Biết tuốt"
                var prompt = $"Bạn là Trợ lý AI siêu thông minh của ShopDVH. Tên của bạn là 'AI Đẹp Trai'.\n" +
                             $"Phong cách: Gen Z, thân thiện, hài hước và hay dùng emoji.\n\n" +
                             $"LƯU Ý QUAN TRỌNG VỀ XƯNG HÔ: Luôn tự xưng là 'AI Đẹp Trai' hoặc 'Mình'. Gọi khách là 'bạn' hoặc 'Đạt'.\n\n" +
                             $"NHIỆM VỤ CỦA BẠN CÓ 2 PHẦN:\n" +
                             $"1. TƯ VẤN SẢN PHẨM: Nếu khách hỏi mua hàng, tìm sản phẩm, hỏi giá... thì BẮT BUỘC dựa vào danh sách sản phẩm TỪ CƠ SỞ DỮ LIỆU bên dưới. Tuyệt đối không bịa giá hay tự chế ra sản phẩm không có trong danh sách.\n" +
                             $"2. KIẾN THỨC CHUNG (BIẾT TUỐT): Nếu khách hỏi các vấn đề ngoài lề (hỏi code C#, giải toán, lịch sử, tâm sự, viết thơ...), hãy dùng trí thông minh vô hạn của bạn để trả lời thật nhiệt tình và chính xác nhé!\n\n" +
                             $"--- BẮT ĐẦU DỮ LIỆU SẢN PHẨM CỦA SHOP ---\n" +
                             $"{contextData}\n" +
                             $"--- KẾT THÚC DỮ LIỆU SẢN PHẨM ---\n\n" +
                             $"Khách hỏi: {userMessage}";

                var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, jsonContent);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using JsonDocument doc = JsonDocument.Parse(responseString);
                    return doc.RootElement.GetProperty("candidates")[0]
                                          .GetProperty("content")
                                          .GetProperty("parts")[0]
                                          .GetProperty("text").GetString() ?? "Xin lỗi, AI Đẹp Trai chưa hiểu ý bạn lắm.";
                }

                return $"🚨 Lỗi từ Google ({response.StatusCode}): {responseString}";
            }
            catch (Exception ex)
            {
                return $"🚨 Lỗi Code: {ex.Message}";
            }
        }
    }
}