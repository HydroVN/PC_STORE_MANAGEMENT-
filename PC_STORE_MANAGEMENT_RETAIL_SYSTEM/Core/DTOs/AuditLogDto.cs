using System;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs
{
    public class AuditLogDto
    {
        public int Id { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string KeyValues { get; set; } = string.Empty;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
