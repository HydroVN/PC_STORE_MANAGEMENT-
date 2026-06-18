using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator,Employee")]
    public class AdminOrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IWarrantyService _warrantyService;

        public AdminOrderController(IOrderService orderService, IWarrantyService warrantyService)
        {
            _orderService = orderService;
            _warrantyService = warrantyService;
        }

        private string GetCurrentUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "Staff";
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            try
            {
                await _orderService.UpdateOrderStatusAsync(orderId, status, GetCurrentUserEmail());
                TempData["SuccessMessage"] = $"Đã cập nhật trạng thái đơn hàng #{orderId} thành '{status}'.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Details", new { id = orderId });
        }

        // --- Warranty Claims Management ---
        [HttpGet]
        public async Task<IActionResult> Claims()
        {
            var claims = await _warrantyService.GetClaimsAsync();
            return View(claims);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessClaim(int claimId, string status, string? resolutionNotes)
        {
            try
            {
                var result = await _warrantyService.UpdateClaimStatusAsync(claimId, status, resolutionNotes, GetCurrentUserEmail());
                TempData["SuccessMessage"] = $"Yêu cầu bảo hành #{claimId} đã được xử lý thành công với kết quả '{status}'.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi xử lý yêu cầu bảo hành: {ex.Message}";
            }

            return RedirectToAction("Claims");
        }
    }
}
