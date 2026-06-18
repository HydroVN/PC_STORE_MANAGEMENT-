using System.Collections.Generic;
using System.Threading.Tasks;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces
{
    public interface IAuditLogService
    {
        Task LogActivityAsync(string tableName, string action, string keyValues, string? oldValues, string? newValues, string userEmail);
        Task<IEnumerable<AuditLogDto>> GetLogsAsync();
    }
}
