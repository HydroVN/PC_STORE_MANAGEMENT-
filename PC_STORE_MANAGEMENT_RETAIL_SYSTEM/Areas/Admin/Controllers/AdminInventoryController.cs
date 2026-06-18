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
    public class AdminInventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;
        private readonly IProductService _productService;

        public AdminInventoryController(IInventoryService inventoryService, IProductService productService)
        {
            _inventoryService = inventoryService;
            _productService = productService;
        }

        private string GetCurrentUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "Admin";
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetProductsAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Serials(int? variantId)
        {
            if (variantId == null || variantId == 0)
            {
                var allSerials = await _inventoryService.GetAllSerialsAsync();
                ViewBag.Variant = null;
                return View(allSerials);
            }

            var variant = await _productService.GetVariantByIdAsync(variantId.Value);
            if (variant == null) return NotFound();

            var serials = await _inventoryService.GetSerialsForVariantAsync(variantId.Value);
            ViewBag.Variant = variant;
            return View(serials);
        }

        [HttpPost]
        public async Task<IActionResult> AddSerial(int variantId, string serialNumber)
        {
            if (string.IsNullOrEmpty(serialNumber))
            {
                TempData["ErrorMessage"] = "Số Serial là bắt buộc.";
                return RedirectToAction("Serials", new { variantId });
            }

            try
            {
                await _inventoryService.AddSerialAsync(variantId, serialNumber.Trim(), GetCurrentUserEmail());
                TempData["SuccessMessage"] = "Đăng ký Serial thành công! Tự động tăng tồn kho.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Serials", new { variantId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSerial(int id, int variantId)
        {
            try
            {
                await _inventoryService.DeleteSerialAsync(id, GetCurrentUserEmail());
                TempData["SuccessMessage"] = "Đã xóa Serial thành công! Tự động giảm tồn kho.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Serials", new { variantId });
        }
    }
}
