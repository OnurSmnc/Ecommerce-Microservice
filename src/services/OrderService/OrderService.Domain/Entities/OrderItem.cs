using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Entities
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductUnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => ProductUnitPrice * Quantity;

        public OrderItem()
        {
        }

        public OrderItem(int productId, string productName, decimal productUnitPrice, int quantity)
        {
            //if (productId == Guid.Empty) throw new ArgumentException("ProductId cannot be empty", nameof(productId));
            //if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentException("ProductName is required", nameof(productName));
            //if (productUnitPrice < 0) throw new ArgumentOutOfRangeException(nameof(productUnitPrice), "Unit price cannot be negative");
            //if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero");

            ProductId = productId;
            ProductName = productName;
            ProductUnitPrice = productUnitPrice;
            Quantity = quantity;
        }
    }
}
