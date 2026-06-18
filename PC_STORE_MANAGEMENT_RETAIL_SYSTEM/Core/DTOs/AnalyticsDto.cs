using System.Collections.Generic;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs
{
    public class RevenueDataPoint
    {
        public string Period { get; set; } = string.Empty; // "2026-06-18", "June 2026", etc.
        public decimal Revenue { get; set; }
    }

    public class BestSellerProduct
    {
        public string ProductName { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int UnitsSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class InventoryStatusSummary
    {
        public int TotalProducts { get; set; }
        public int TotalVariants { get; set; }
        public int LowStockCount { get; set; } // Stock > 0 and <= threshold
        public int OutOfStockCount { get; set; } // Stock == 0
    }

    public class AnalyticsDto
    {
        public decimal TotalRevenue { get; set; }
        public int PendingOrdersCount { get; set; }
        public int ActiveWarrantiesCount { get; set; }
        
        public List<RevenueDataPoint> RevenueByDay { get; set; } = new List<RevenueDataPoint>();
        public List<RevenueDataPoint> RevenueByMonth { get; set; } = new List<RevenueDataPoint>();
        public List<BestSellerProduct> BestSellers { get; set; } = new List<BestSellerProduct>();
        public InventoryStatusSummary InventorySummary { get; set; } = new InventoryStatusSummary();
        public List<OrderDto> RecentPendingOrders { get; set; } = new List<OrderDto>();
    }
}
