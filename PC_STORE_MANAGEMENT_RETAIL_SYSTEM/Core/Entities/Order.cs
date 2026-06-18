using System;
using System.Collections.Generic;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // "Pending", "Processing", "Shipped", "Completed", "Cancelled"
        
        // Shipping details
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty; // "CashOnDelivery", "BankTransfer", "CreditCard"

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
