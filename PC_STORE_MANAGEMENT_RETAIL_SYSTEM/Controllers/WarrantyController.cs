using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Models.ViewModels;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Controllers
{
    [Authorize]
    public class WarrantyController : Controller
    {
        private readonly IWarrantyService _warrantyService;

        public WarrantyController(IWarrantyService warrantyService)
        {
            _warrantyService = warrantyService;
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
            var warranties = await _warrantyService.GetUserWarrantiesAsync(GetCurrentUserId());
            var claims = await _warrantyService.GetUserClaimsAsync(GetCurrentUserId());
            ViewBag.Claims = claims;
            return View(warranties);
        }

        [HttpGet]
        public IActionResult Claim(string? serialNumber = null)
        {
            return View(new ClaimViewModel { SerialNumber = serialNumber ?? string.Empty });
        }

        [HttpPost]
        public async Task<IActionResult> Claim(ClaimViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _warrantyService.FileClaimAsync(model.SerialNumber, model.Description, GetCurrentUserEmail());
                TempData["SuccessMessage"] = "Gửi yêu cầu hỗ trợ bảo hành thành công. Nhân viên sẽ liên hệ lại sớm nhất.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }
    }
}
