using System.ComponentModel.DataAnnotations;

namespace HighlandCoffeeShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; }
        public string Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; } // giá mặc định (size M)

        public string ImageUrl { get; set; }
        public string Category { get; set; }

        // Thêm phần mở rộng:
        [Range(0, 5)]
        public double Rating { get; set; } // Số sao đánh giá trung bình

        [Range(0, double.MaxValue)]
        public decimal PriceS { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PriceM { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PriceL { get; set; }
    }
}