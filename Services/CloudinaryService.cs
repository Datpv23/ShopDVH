using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace ShopDVH.Services
{
    public class CloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration config)
        {
            // Đạt kiểm tra trong appsettings.json xem là "Cloudinary" hay "CloudinarySettings" nhé
            var account = new Account(
                config["Cloudinary:CloudName"],
                config["Cloudinary:ApiKey"],
                config["Cloudinary:ApiSecret"]
            );
            _cloudinary = new Cloudinary(account);
        }

        // --- HÀM CHO PRODUCT (Đạt thêm đoạn này vào nè) ---
        public async Task<ImageUploadResult> UploadImageAsync(IFormFile file)
        {
            var uploadResult = new ImageUploadResult();
            if (file != null && file.Length > 0)
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    // Tự động căn chỉnh kích thước cho sản phẩm đẹp hơn
                    Transformation = new Transformation().Height(500).Width(500).Crop("fill")
                };
                uploadResult = await _cloudinary.UploadAsync(uploadParams);
            }
            return uploadResult;
        }

        // --- HÀM CHO SHORTS (Giữ nguyên của Đạt) ---
        public async Task<string> UploadVideoAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            using var stream = file.OpenReadStream();
            var uploadParams = new VideoUploadParams()
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "ShopDVH_Shorts"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl?.ToString();
        }
        // Thêm vào trong class CloudinaryService
        public async Task<DeletionResult> DeleteImageAsync(string publicId)
        {
            var deleteParams = new DeletionParams(publicId);
            return await _cloudinary.DestroyAsync(deleteParams);
        }
        // Hàm chuyên dụng để xóa Video trên Cloudinary
        public async Task<DeletionResult> DeleteVideoAsync(string publicId)
        {
            var deleteParams = new DeletionParams(publicId)
            {
                // Sửa ở đây nè Đạt: Bỏ dấu ngoặc kép và dùng ResourceType.Video
                ResourceType = ResourceType.Video
            };
            return await _cloudinary.DestroyAsync(deleteParams);
        }

    }
}