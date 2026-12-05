namespace OrderService.Application.Models
{
    public sealed class BasketSnapshot
    {
        public string BuyerId { get; set; } = string.Empty;
        public List<BasketItemSnapshot> Items { get; set; } = new();
        public string CouponCode { get; set; } = string.Empty;
        public decimal DiscountRate { get; set; }
    }

    public sealed class BasketItemSnapshot
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}