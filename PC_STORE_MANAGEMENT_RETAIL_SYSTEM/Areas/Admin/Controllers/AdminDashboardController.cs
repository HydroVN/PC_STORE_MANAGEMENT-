using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator,Employee")]
    public class AdminDashboardController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IInventoryService _inventoryService;
        private readonly IAuditLogService _auditLogService;

        public AdminDashboardController(IOrderService orderService, IInventoryService inventoryService, IAuditLogService auditLogService)
        {
            _orderService = orderService;
            _inventoryService = inventoryService;
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var analytics = await _orderService.GetDashboardAnalyticsAsync();
            var lowStock = await _inventoryService.GetLowStockVariantsAsync();
            
            ViewBag.LowStock = lowStock;
            
            return View(analytics);
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> AuditLogs()
        {
            var logs = await _auditLogService.GetLogsAsync();
            return View(logs);
        }
    }
}
