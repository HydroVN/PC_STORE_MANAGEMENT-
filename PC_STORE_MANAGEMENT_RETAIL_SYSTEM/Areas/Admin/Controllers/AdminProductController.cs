using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator,Employee")]
    public class AdminProductController : Controller
    {
        private readonly IProductService _productService;

        public AdminProductController(IProductService productService)
        {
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
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _productService.GetCategoriesAsync();
            return View(new ProductDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _productService.GetCategoriesAsync();
                return View(dto);
            }

            await _productService.CreateProductAsync(dto);
            TempData["SuccessMessage"] = "Thêm sản phẩm mới thành công.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = await _productService.GetCategoriesAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _productService.GetCategoriesAsync();
                return View(dto);
            }

            try
            {
                await _productService.UpdateProductAsync(id, dto);
                TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categories = await _productService.GetCategoriesAsync();
                return View(dto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteProductAsync(id, GetCurrentUserEmail());
            TempData["SuccessMessage"] = "Đã xóa sản phẩm thành công (Áp dụng Xóa Mềm).";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Restore(int id)
        {
            await _productService.RestoreProductAsync(id);
            TempData["SuccessMessage"] = "Đã khôi phục sản phẩm thành công.";
            return RedirectToAction("Index");
        }

        // --- Categories ---
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await _productService.GetCategoriesAsync();
            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(string name, int? parentCategoryId = null)
        {
            if (string.IsNullOrEmpty(name))
            {
                TempData["ErrorMessage"] = "Tên danh mục không thể để trống.";
            }
            else
            {
                await _productService.CreateCategoryAsync(name, parentCategoryId);
                TempData["SuccessMessage"] = "Tạo danh mục mới thành công.";
            }
            return RedirectToAction("Categories");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _productService.DeleteCategoryAsync(id, GetCurrentUserEmail());
            TempData["SuccessMessage"] = "Đã xóa danh mục thành công.";
            return RedirectToAction("Categories");
        }

        // --- Variants (SKUs) ---
        [HttpPost]
        public async Task<IActionResult> AddVariant(int productId, string sku, string name, decimal priceAdjustment)
        {
            if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name))
            {
                TempData["ErrorMessage"] = "Tên cấu hình và mã SKU là bắt buộc.";
                return RedirectToAction("Edit", new { id = productId });
            }

            try
            {
                var dto = new ProductVariantDto
                {
                    ProductId = productId,
                    Sku = sku.Trim(),
                    Name = name.Trim(),
                    PriceAdjustment = priceAdjustment,
                    Stock = 0 // Initial stock starts at 0, serials are added in inventory management to increase stock
                };

                await _productService.CreateVariantAsync(dto);
                TempData["SuccessMessage"] = "Thêm cấu hình sản phẩm (SKU) thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Edit", new { id = productId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteVariant(int id, int productId)
        {
            try
            {
                await _productService.DeleteVariantAsync(id, GetCurrentUserEmail());
                TempData["SuccessMessage"] = "Đã xóa cấu hình sản phẩm thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Edit", new { id = productId });
        }
    }
}
