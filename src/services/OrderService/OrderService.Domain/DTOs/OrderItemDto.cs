using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Domain.DTOs
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductUnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
