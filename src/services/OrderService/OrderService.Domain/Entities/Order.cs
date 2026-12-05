namespace OrderService.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public string BuyerId { get; private set; } = string.Empty;
        public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
        public Address ShippingAddress { get; private set; } = null!;

        public string CouponCode { get; private set; } = string.Empty;
        public decimal DiscountRate { get; private set; }

        private readonly List<OrderItem> _orderItems = new();
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

        public decimal RawTotalPrice => _orderItems.Sum(x => x.LineTotal);
        public decimal TotalDiscount => Math.Round(RawTotalPrice * DiscountRate, 2);
        public decimal FinalTotalPrice => RawTotalPrice - TotalDiscount;

        public Order() { }

        public Order(Guid id, string buyerId, Address shippingAddress,
                     string couponCode, decimal discountRate)
        {
            //if (string.IsNullOrWhiteSpace(buyerId))
            //    throw new ArgumentException("BuyerId is required.", nameof(buyerId));
            //if (discountRate < 0 || discountRate > 1)
            //    throw new ArgumentOutOfRangeException(nameof(discountRate));

            Id = id;
            BuyerId = buyerId;
            ShippingAddress = shippingAddress ?? throw new ArgumentNullException(nameof(shippingAddress));
            CouponCode = couponCode ?? string.Empty;
            DiscountRate = discountRate;
        }

        public void AddOrderItem(int productId, string productName, decimal unitPrice, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));

            var existingItem = _orderItems.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null)
                existingItem.Quantity += quantity;
            else
                _orderItems.Add(new OrderItem(productId, productName, unitPrice, quantity));
        }
    }
}