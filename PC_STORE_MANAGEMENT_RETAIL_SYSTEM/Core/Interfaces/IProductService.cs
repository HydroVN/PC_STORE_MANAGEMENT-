using System.Collections.Generic;
using System.Threading.Tasks;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces
{
    public interface IProductService
    {
        // Products
        Task<IEnumerable<ProductDto>> GetProductsAsync(string? search = null, int? categoryId = null);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(ProductDto dto);
        Task<ProductDto> UpdateProductAsync(int id, ProductDto dto);
        Task DeleteProductAsync(int id, string deletedBy);
        Task RestoreProductAsync(int id);

        // Variants
        Task<ProductVariantDto?> GetVariantByIdAsync(int id);
        Task<ProductVariantDto> CreateVariantAsync(ProductVariantDto dto);
        Task<ProductVariantDto> UpdateVariantAsync(int id, ProductVariantDto dto);
        Task DeleteVariantAsync(int id, string deletedBy);

        // Categories
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<Category> CreateCategoryAsync(string name, int? parentId = null);
        Task DeleteCategoryAsync(int id, string deletedBy);
    }
}
