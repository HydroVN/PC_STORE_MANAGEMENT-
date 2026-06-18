using System.Collections.Generic;
using System.Threading.Tasks;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces
{
    public interface IWarrantyService
    {
        // Warranties
        Task<WarrantyDto?> GetWarrantyBySerialAsync(string serialNumber);
        Task<IEnumerable<WarrantyDto>> GetUserWarrantiesAsync(int userId);
        Task<IEnumerable<WarrantyDto>> GetAllWarrantiesAsync();
        Task CreateWarrantyAsync(int orderItemId, string serialNumber, int durationMonths);
        
        // Claims
        Task<WarrantyClaimDto> FileClaimAsync(string serialNumber, string description, string userEmail);
        Task<IEnumerable<WarrantyClaimDto>> GetClaimsAsync();
        Task<IEnumerable<WarrantyClaimDto>> GetUserClaimsAsync(int userId);
        Task<WarrantyClaimDto> UpdateClaimStatusAsync(int claimId, string status, string? resolutionNotes, string userEmail);
    }
}
