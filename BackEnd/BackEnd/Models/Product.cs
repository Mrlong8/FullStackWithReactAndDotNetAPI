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

        public string Name { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
        public string SeoAlias { get; set; }
        public string SeoDescription { get; set; }
        public string SeoKeyword { get; set; }
        public string SeoTitle { get; set; }
        public string CategoryIds { get; set; }
        public string  CategoryName { get; set; }
        public string  FullName { get; set; }
        public string  Adress { get; set; }
    }
}
