using System.ComponentModel.DataAnnotations;

namespace ShopDVH.Models
{
    public class ShortLike
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public int VideoShortId { get; set; }
    }
}