using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditLogService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogActivityAsync(string tableName, string action, string keyValues, string? oldValues, string? newValues, string userEmail)
        {
            var log = new AuditLog
            {
                TableName = tableName,
                Action = action,
                KeyValues = keyValues,
                OldValues = oldValues,
                NewValues = newValues,
                UserEmail = userEmail,
                Timestamp = DateTime.UtcNow
            };

            await _unitOfWork.Repository<AuditLog>().AddAsync(log);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLogDto>> GetLogsAsync()
        {
            var logs = await _unitOfWork.Repository<AuditLog>().Query()
                .OrderByDescending(al => al.Timestamp)
                .ToListAsync();

            return logs.Select(l => new AuditLogDto
            {
                Id = l.Id,
                TableName = l.TableName,
                Action = l.Action,
                KeyValues = l.KeyValues,
                OldValues = l.OldValues,
                NewValues = l.NewValues,
                UserEmail = l.UserEmail,
                Timestamp = l.Timestamp
            });
        }
    }
}
