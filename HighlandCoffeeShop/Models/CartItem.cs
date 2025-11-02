namespace HighlandCoffeeShop.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
    }
}