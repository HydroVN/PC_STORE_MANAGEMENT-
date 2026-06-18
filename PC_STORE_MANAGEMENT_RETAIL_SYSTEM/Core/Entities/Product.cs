using System.Collections.Generic;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
