using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopDVH.Data;
using ShopDVH.Models;
using ShopDVH.Services;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CloudinaryService _cloudinaryService; // Dùng để upload ảnh

    public ProductController(ApplicationDbContext context, CloudinaryService cloudinaryService)
    {
        _context = context;
        _cloudinaryService = cloudinaryService;
    }

    // GET: Product/Create (Hàm này để hiện cái Form cho Đạt nhập)
    public IActionResult Create()
    {
        // Lấy danh sách Category để đổ vào Dropdown cho Đạt chọn
        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    // POST: Product/Create (Hàm này để xử lý khi Đạt nhấn nút "Lưu")
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product, IFormFile ImageFile)
    {
        if (ModelState.IsValid)
        {
            // 1. Xử lý upload ảnh lên Cloudinary
            if (ImageFile != null)
            {
                var uploadResult = await _cloudinaryService.UploadImageAsync(ImageFile);
                product.ImageUrl = uploadResult.SecureUrl.ToString();
            }

            // 2. Lưu vào Database
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), "Home"); // Lưu xong cho về trang chủ
        }

        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        return View(product);
    }
    // --- PHẦN SỬA SẢN PHẨM ---
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product, IFormFile? ImageFile)
    {
        if (id != product.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (ImageFile != null)
            {
                // 1. Xóa ảnh cũ trên Cloudinary (nếu muốn tiết kiệm)
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldPublicId = product.ImageUrl.Split('/').Last().Split('.').First();
                    await _cloudinaryService.DeleteImageAsync(oldPublicId);
                }
                // 2. Up ảnh mới
                var uploadResult = await _cloudinaryService.UploadImageAsync(ImageFile);
                product.ImageUrl = uploadResult.SecureUrl.ToString();
            }
            _context.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }
        return View(product);
    }

    // --- PHẦN XÓA SẢN PHẨM ---
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(m => m.Id == id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var publicId = product.ImageUrl.Split('/').Last().Split('.').First();
                await _cloudinaryService.DeleteImageAsync(publicId);
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index", "Home");
    }
    // --- THÊM BANNER (Chỉ Admin) ---
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddBanner(IFormFile bannerFile)
    {
        if (bannerFile != null)
        {
            var uploadResult = await _cloudinaryService.UploadImageAsync(bannerFile);
            var banner = new Banner
            {
                ImageUrl = uploadResult.SecureUrl.ToString(),
                PublicId = uploadResult.PublicId
            };
            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index", "Home");
    }

    // --- XÓA BANNER (Chỉ Admin) ---
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> DeleteBanner(int id)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner != null)
        {
            // Xóa trên Cloudinary
            await _cloudinaryService.DeleteImageAsync(banner.PublicId);
            // Xóa trong Database
            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index", "Home");
    }
    // --- HÀM QUICK VIEW (XEM NHANH SẢN PHẨM) ---
    [HttpGet]
    public async Task<IActionResult> QuickView(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        // Trả về một file giao diện nhỏ (Partial View)
        return PartialView("_QuickView", product);
    }

}