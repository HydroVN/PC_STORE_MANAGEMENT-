using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IOrderService _orderService;

        public CartController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = await _orderService.GetCartAsync(GetCurrentUserId());
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int variantId, int quantity = 1)
        {
            try
            {
                await _orderService.AddToCartAsync(GetCurrentUserId(), variantId, quantity);
                TempData["SuccessMessage"] = "Đã thêm sản phẩm vào giỏ hàng thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int variantId, int quantity)
        {
            try
            {
                await _orderService.UpdateCartQuantityAsync(GetCurrentUserId(), variantId, quantity);
                TempData["SuccessMessage"] = "Giỏ hàng đã được cập nhật.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int variantId)
        {
            await _orderService.RemoveFromCartAsync(GetCurrentUserId(), variantId);
            TempData["SuccessMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            await _orderService.ClearCartAsync(GetCurrentUserId());
            TempData["SuccessMessage"] = "Đã xóa sạch giỏ hàng.";
            return RedirectToAction("Index");
        }
    }
}
