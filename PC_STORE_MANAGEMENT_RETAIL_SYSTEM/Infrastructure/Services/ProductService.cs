using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // --- Products ---
        public async Task<IEnumerable<ProductDto>> GetProductsAsync(string? search = null, int? categoryId = null)
        {
            var query = _unitOfWork.Repository<Product>().Query()
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await query.ToListAsync();

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                BasePrice = p.BasePrice,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? string.Empty,
                ImageUrl = p.ImageUrl,
                Variants = p.Variants.Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    ProductId = v.ProductId,
                    Sku = v.Sku,
                    Name = v.Name,
                    PriceAdjustment = v.PriceAdjustment,
                    FinalPrice = p.BasePrice + v.PriceAdjustment,
                    Stock = v.Stock
                }).ToList()
            });
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Repository<Product>().Query()
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                BasePrice = product.BasePrice,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,
                ImageUrl = product.ImageUrl,
                Variants = product.Variants.Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    ProductId = v.ProductId,
                    Sku = v.Sku,
                    Name = v.Name,
                    PriceAdjustment = v.PriceAdjustment,
                    FinalPrice = product.BasePrice + v.PriceAdjustment,
                    Stock = v.Stock
                }).ToList()
            };
        }

        public async Task<ProductDto> CreateProductAsync(ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                BasePrice = dto.BasePrice,
                CategoryId = dto.CategoryId,
                ImageUrl = dto.ImageUrl
            };

            await _unitOfWork.Repository<Product>().AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            dto.Id = product.Id;
            return dto;
        }

        public async Task<ProductDto> UpdateProductAsync(int id, ProductDto dto)
        {
            var productRepo = _unitOfWork.Repository<Product>();
            var product = await productRepo.GetByIdAsync(id);
            if (product == null) throw new InvalidOperationException("Product not found");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.BasePrice = dto.BasePrice;
            product.CategoryId = dto.CategoryId;
            product.ImageUrl = dto.ImageUrl;

            productRepo.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return dto;
        }

        public async Task DeleteProductAsync(int id, string deletedBy)
        {
            var productRepo = _unitOfWork.Repository<Product>();
            var product = await productRepo.GetByIdAsync(id);
            if (product != null)
            {
                // Soft delete will be handled by DbContext interceptor on Remove
                productRepo.Remove(product);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task RestoreProductAsync(int id)
        {
            // Soft delete bypass: to restore, we need to ignore query filters
            var product = await _unitOfWork.Repository<Product>().Query()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product != null && product.IsDeleted)
            {
                product.IsDeleted = false;
                product.DeletedAt = null;
                product.DeletedBy = null;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        // --- Variants ---
        public async Task<ProductVariantDto?> GetVariantByIdAsync(int id)
        {
            var variant = await _unitOfWork.Repository<ProductVariant>().Query()
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (variant == null) return null;

            return new ProductVariantDto
            {
                Id = variant.Id,
                ProductId = variant.ProductId,
                Sku = variant.Sku,
                Name = variant.Name,
                PriceAdjustment = variant.PriceAdjustment,
                FinalPrice = (variant.Product?.BasePrice ?? 0) + variant.PriceAdjustment,
                Stock = variant.Stock
            };
        }

        public async Task<ProductVariantDto> CreateVariantAsync(ProductVariantDto dto)
        {
            var variant = new ProductVariant
            {
                ProductId = dto.ProductId,
                Sku = dto.Sku,
                Name = dto.Name,
                PriceAdjustment = dto.PriceAdjustment,
                Stock = dto.Stock
            };

            await _unitOfWork.Repository<ProductVariant>().AddAsync(variant);
            await _unitOfWork.SaveChangesAsync();

            dto.Id = variant.Id;
            return dto;
        }

        public async Task<ProductVariantDto> UpdateVariantAsync(int id, ProductVariantDto dto)
        {
            var variantRepo = _unitOfWork.Repository<ProductVariant>();
            var variant = await variantRepo.GetByIdAsync(id);
            if (variant == null) throw new InvalidOperationException("Variant not found");

            variant.Sku = dto.Sku;
            variant.Name = dto.Name;
            variant.PriceAdjustment = dto.PriceAdjustment;
            variant.Stock = dto.Stock;

            variantRepo.Update(variant);
            await _unitOfWork.SaveChangesAsync();

            return dto;
        }

        public async Task DeleteVariantAsync(int id, string deletedBy)
        {
            var variantRepo = _unitOfWork.Repository<ProductVariant>();
            var variant = await variantRepo.GetByIdAsync(id);
            if (variant != null)
            {
                variantRepo.Remove(variant);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        // --- Categories ---
        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _unitOfWork.Repository<Category>().Query()
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _unitOfWork.Repository<Category>().Query()
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category> CreateCategoryAsync(string name, int? parentId = null)
        {
            var category = new Category
            {
                Name = name,
                ParentCategoryId = parentId
            };

            await _unitOfWork.Repository<Category>().AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return category;
        }

        public async Task DeleteCategoryAsync(int id, string deletedBy)
        {
            var catRepo = _unitOfWork.Repository<Category>();
            var cat = await catRepo.GetByIdAsync(id);
            if (cat != null)
            {
                catRepo.Remove(cat);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
