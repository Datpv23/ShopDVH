using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopDVH.Data;
using ShopDVH.Models;
using ShopDVH.Services;

namespace ShopDVH.Controllers
{
    public class ShortsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CloudinaryService _cloudinaryService;

        public ShortsController(ApplicationDbContext context, CloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<IActionResult> Index()
        {
            var shorts = await _context.VideoShorts
                .Include(s => s.Product)
                .Include(s => s.Comments)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            ViewBag.Products = await _context.Products.ToListAsync();

            // --- LẤY FULLNAME TỪ BẢNG APPLICATIONUSER ---
            // Lọc ra các UserName (Email) đang có video
            var userNames = shorts.Select(s => s.UserName).Distinct().ToList();

            // Tìm các tài khoản có UserName tương ứng và lấy FullName
            var userFullNames = await _context.Users
                .OfType<ApplicationUser>() // Ép kiểu sang ApplicationUser để thấy được thuộc tính FullName
                .Where(u => userNames.Contains(u.UserName))
                .ToDictionaryAsync(u => u.UserName, u => u.FullName);

            // Truyền sang View
            ViewBag.UserFullNames = userFullNames;

            List<int> likedVideoIds = new List<int>();
            if (User.Identity.IsAuthenticated)
            {
                likedVideoIds = await _context.ShortLikes
                    .Where(l => l.UserId == User.Identity.Name)
                    .Select(l => l.VideoShortId)
                    .ToListAsync();
            }
            ViewBag.LikedVideoIds = likedVideoIds;

            return View(shorts);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string title, int? productId, IFormFile videoFile)
        {
            if (videoFile == null) return RedirectToAction("Index");
            string videoUrl = await _cloudinaryService.UploadVideoAsync(videoFile);
            if (string.IsNullOrEmpty(videoUrl)) return RedirectToAction("Index");

            var newShort = new VideoShort
            {
                Title = title,
                VideoUrl = videoUrl,
                ProductId = productId,
                CreatedAt = DateTime.Now,
                UserName = User.Identity.Name ?? "Ẩn danh"
            };

            _context.VideoShorts.Add(newShort);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLike(int id)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "PleaseLogin" });

            var userId = User.Identity.Name;
            var video = await _context.VideoShorts.FindAsync(id);
            if (video == null) return Json(new { success = false });

            var existingLike = await _context.ShortLikes
                .FirstOrDefaultAsync(l => l.VideoShortId == id && l.UserId == userId);

            bool liked;
            if (existingLike == null)
            {
                _context.ShortLikes.Add(new ShortLike { VideoShortId = id, UserId = userId });
                liked = true;
            }
            else
            {
                _context.ShortLikes.Remove(existingLike);
                liked = false;
            }

            // Chỉ save 1 lần cho like/unlike
            await _context.SaveChangesAsync();

            // Đếm lại sau khi save xong
            int realLikes = await _context.ShortLikes.CountAsync(l => l.VideoShortId == id);

            // Dùng ExecuteUpdateAsync để tránh EF tracking conflict (không dùng video.Likes = ... rồi SaveChanges lần 2)
            await _context.VideoShorts
                .Where(v => v.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(v => v.Likes, realLikes));

            return Json(new { success = true, newLikes = realLikes, liked });
        }

        [HttpGet]
        public async Task<IActionResult> GetComments(int videoId)
        {
            var comments = await _context.ShortComments
                .Where(c => c.VideoShortId == videoId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    c.UserName,
                    c.Content,
                    Date = c.CreatedAt.ToString("dd/MM HH:mm")
                })
                .ToListAsync();

            return Json(comments);
        }

        [HttpPost]
        public async Task<IActionResult> PostComment(int videoId, string content)
        {
            if (!User.Identity.IsAuthenticated || string.IsNullOrWhiteSpace(content))
                return Json(new { success = false });

            var comment = new ShortComment
            {
                VideoShortId = videoId,
                Content = content,
                UserName = User.Identity.Name
            };

            _context.ShortComments.Add(comment);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteVideo(int id)
        {
            // Tìm video và bao gồm cả User để kiểm tra quyền
            var video = await _context.VideoShorts.FindAsync(id);

            if (video == null || (video.UserName != User.Identity.Name && !User.IsInRole("Admin")))
                return Json(new { success = false, message = "Không có quyền xóa hoặc video không tồn tại" });

            // --- 1. XỬ LÝ XÓA TRÊN CLOUDINARY ---
            if (!string.IsNullOrEmpty(video.VideoUrl))
            {
                try
                {
                    // Tách PublicId từ link: .../ShopDVH_Shorts/abcxyz.mp4 -> ShopDVH_Shorts/abcxyz
                    var segments = video.VideoUrl.Split('/');
                    var fileNameWithExt = segments.Last(); // abcxyz.mp4
                    var publicIdWithoutExt = fileNameWithExt.Split('.').First(); // abcxyz

                    // Kết hợp với Folder mà Đạt đã đặt lúc Upload
                    var fullPublicId = $"ShopDVH_Shorts/{publicIdWithoutExt}";

                    await _cloudinaryService.DeleteVideoAsync(fullPublicId);
                }
                catch (Exception ex)
                {
                    // Nếu lỗi xóa trên mây thì log lại nhưng vẫn cho xóa DB để tránh kẹt dữ liệu
                    Console.WriteLine("Lỗi xóa Cloudinary: " + ex.Message);
                }
            }

            // --- 2. XỬ LÝ XÓA TRONG DATABASE ---

            // Xóa Like liên quan
            var likes = _context.ShortLikes.Where(l => l.VideoShortId == id);
            _context.ShortLikes.RemoveRange(likes);

            // Xóa Comment liên quan
            var comments = _context.ShortComments.Where(c => c.VideoShortId == id);
            _context.ShortComments.RemoveRange(comments);

            // Xóa chính Video đó
            _context.VideoShorts.Remove(video);

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}