using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Models.ViewModels;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IOrderService _orderService;

        public CheckoutController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        private string GetCurrentUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value ?? "Guest";
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cartItems = await _orderService.GetCartAsync(GetCurrentUserId());
            if (cartItems == null || !System.Linq.Enumerable.Any(cartItems))
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống. Không thể thanh toán.";
                return RedirectToAction("Index", "Cart");
            }
            ViewBag.CartItems = cartItems;
            return View(new CheckoutViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(CheckoutViewModel model)
        {
            var cartItems = await _orderService.GetCartAsync(GetCurrentUserId());
            if (cartItems == null || !System.Linq.Enumerable.Any(cartItems))
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống. Không thể thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CartItems = cartItems;
                return View(model);
            }

            try
            {
                var order = await _orderService.CheckoutAsync(
                    GetCurrentUserId(),
                    model.ShippingAddress,
                    model.PaymentMethod,
                    GetCurrentUserEmail()
                );

                TempData["SuccessMessage"] = "Đặt hàng thành công!";
                return RedirectToAction("Confirmation", new { orderId = order.Id });
            }
            catch (ConcurrencyException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.CartItems = cartItems;
                return View(model);
            }
            catch (StockException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.CartItems = cartItems;
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra trong quá trình xử lý: " + ex.Message);
                ViewBag.CartItems = cartItems;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null || order.UserId != GetCurrentUserId())
                return NotFound();

            return View(order);
        }
    }
}
