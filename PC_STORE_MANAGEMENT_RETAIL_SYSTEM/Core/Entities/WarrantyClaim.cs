using System;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class WarrantyClaim : BaseEntity
    {
        public int WarrantyId { get; set; }
        public Warranty? Warranty { get; set; }
        public DateTime ClaimDate { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // "Pending", "Processing", "Repaired", "Replaced", "Rejected"
        public string? ResolutionNotes { get; set; }
    }
}
