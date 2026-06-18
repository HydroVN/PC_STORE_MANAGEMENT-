namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public int ProductVariantId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string VariantName { get; set; } = string.Empty;
        public string? AssignedSerial { get; set; }
        public decimal Price { get; set; }
    }
}
