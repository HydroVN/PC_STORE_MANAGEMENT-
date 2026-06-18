using System.Collections.Generic;
using System.Threading.Tasks;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces
{
    public interface IInventoryService
    {
        // Stock management
        Task<int> GetStockAsync(int variantId);
        Task UpdateStockAsync(int variantId, int quantityChange, string userEmail);
        Task ValidateStockAvailableAsync(int variantId, int requestedQty);
        
        // Serial number management
        Task<ProductSerial?> GetSerialByNumberAsync(string serialNumber);
        Task<IEnumerable<ProductSerial>> GetSerialsForVariantAsync(int variantId);
        Task<IEnumerable<ProductSerial>> GetAllSerialsAsync();
        Task AddSerialAsync(int variantId, string serialNumber, string userEmail);
        Task DeleteSerialAsync(int id, string deletedBy);
        Task UpdateSerialStatusAsync(string serialNumber, string status, string userEmail);
        
        // Low Stock warnings
        Task<IEnumerable<ProductVariant>> GetLowStockVariantsAsync(int threshold = 3);
    }
}
