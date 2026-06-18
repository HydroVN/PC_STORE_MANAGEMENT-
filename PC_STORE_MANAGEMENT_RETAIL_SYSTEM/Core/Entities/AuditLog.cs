using System;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // "Create", "Update", "Delete"
        public string KeyValues { get; set; } = string.Empty; // Primary key in JSON
        public string? OldValues { get; set; } // Old row state in JSON
        public string? NewValues { get; set; } // New row state in JSON
        public string UserEmail { get; set; } = string.Empty; // Actor email
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
