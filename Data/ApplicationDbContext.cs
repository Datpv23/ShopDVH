using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopDVH.Models;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser> // Dùng ApplicationUser ở đây
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<VideoShort> VideoShorts { get; set; } // Chỉ giữ 1 dòng này
    public DbSet<ShortComment> ShortComments { get; set; }
    public DbSet<ShortLike> ShortLikes { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Banner> Banners { get; set; }
    public DbSet<ShippingAddress> ShippingAddresses { get; set; }
    public DbSet<Order> Order { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<VideoShort>().ToTable("VideoShorts");
        modelBuilder.Entity<Order>()
        .Property(o => o.TotalAmount)
        .HasColumnType("decimal(18,2)");
    }
}