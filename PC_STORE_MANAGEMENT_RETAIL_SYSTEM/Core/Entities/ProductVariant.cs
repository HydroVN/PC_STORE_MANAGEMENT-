using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class ProductVariant : BaseEntity
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty; // e.g. "Intel i9-13900K - Retail Box"
        public decimal PriceAdjustment { get; set; } // added to base price
        public int Stock { get; set; }

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public ICollection<ProductSerial> Serials { get; set; } = new List<ProductSerial>();
    }
}
