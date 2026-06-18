namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class ProductSerial : BaseEntity
    {
        public int ProductVariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "InStock"; // "InStock", "Sold", "Defective", "Returned"
    }
}
