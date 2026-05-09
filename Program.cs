using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using ShopDVH.Data;
using ShopDVH.Models;
using ShopDVH.Services;


var builder = WebApplication.CreateBuilder(args);

// 1. Lấy chuỗi kết nối từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 2. Đăng ký ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// --- Fix lỗi IEmailSender ---
builder.Services.AddTransient<IEmailSender, EmailSender>();

// 3. Đăng ký Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>() // <--- ĐẠT THÊM DÒNG NÀY VÀO ĐÂY NÈ!
.AddEntityFrameworkStores<ApplicationDbContext>();
// 4. CẤU HÌNH SESSION
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 5. Thêm các service của MVC
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<CloudinaryService>();
builder.Services.AddHttpClient<ShopDVH.Services.GeminiAIService>();

// 6. Đăng ký HttpClient và Service AI (AI Bot)
builder.Services.AddHttpClient<GeminiAIService>();

// 7. Bật tính năng SignalR (Cho tính năng Chat)
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// KÍCH HOẠT SESSION
app.UseSession();

// BẢO MẬT & XÁC THỰC (Phải nằm trên các lệnh Map)
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages().WithStaticAssets();
app.MapHub<ShopDVH.Hubs.ChatHub>("/chatHub");
app.Run();