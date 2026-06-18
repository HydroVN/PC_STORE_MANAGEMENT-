using System.Collections.Generic;
using System.Threading.Tasks;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces
{
    public interface IOrderService
    {
        // DB-backed Cart
        Task<IEnumerable<CartItemDto>> GetCartAsync(int userId);
        Task AddToCartAsync(int userId, int variantId, int quantity);
        Task UpdateCartQuantityAsync(int userId, int variantId, int quantity);
        Task RemoveFromCartAsync(int userId, int variantId);
        Task ClearCartAsync(int userId);

        // Checkout & Orders
        Task<OrderDto> CheckoutAsync(int userId, string shippingAddress, string paymentMethod, string userEmail);
        Task<OrderDto?> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId);
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto> UpdateOrderStatusAsync(int orderId, string status, string userEmail);
        
        // Reporting
        Task<AnalyticsDto> GetDashboardAnalyticsAsync();
    }
}
