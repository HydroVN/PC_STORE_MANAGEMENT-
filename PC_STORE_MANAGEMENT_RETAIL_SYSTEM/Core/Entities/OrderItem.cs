namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductVariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }
        public string? AssignedSerial { get; set; } // The hardware serial number if applicable
        public decimal Price { get; set; }
    }
}
