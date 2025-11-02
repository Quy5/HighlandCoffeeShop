using System.ComponentModel.DataAnnotations;

namespace HighlandCoffeeShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required, EmailAddress]
        public string CustomerEmail { get; set; }

        [Required, Phone]
        public string CustomerPhone { get; set; }

        [Required]
        public string CustomerAddress { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public decimal Total { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Completed, Cancelled

        public string? UserId { get; set; }
    }
}