using System;
using System.Collections.Generic;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class Warranty : BaseEntity
    {
        public int OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Active"; // "Active", "Expired", "Voided", "Claimed"

        public ICollection<WarrantyClaim> Claims { get; set; } = new List<WarrantyClaim>();
    }
}
