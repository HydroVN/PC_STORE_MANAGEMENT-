using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Models;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var featuredProducts = await _productService.GetProductsAsync();
            return View(featuredProducts);
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null, string? message = null)
        {
            ViewBag.StatusCode = statusCode ?? 500;
            ViewBag.ErrorMessage = message ?? "An unexpected server-side error occurred. Please contact our support team.";
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
