using System.ComponentModel.DataAnnotations;

namespace ShopDVH.Models
{
    public class VideoShort
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string VideoUrl { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int? ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public int Likes { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? UserName { get; set; }

        public virtual ICollection<ShortComment> Comments { get; set; } = new List<ShortComment>();
    }
}