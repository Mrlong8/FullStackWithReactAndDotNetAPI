using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "SkuRequiredErroMeg")]
        public string Sku { get; set; }
        public float Price { get; set; }
        public float? DiscountPrice { get; set; }
        public bool IsActive { get; set; }
        public string ImageUrl { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
