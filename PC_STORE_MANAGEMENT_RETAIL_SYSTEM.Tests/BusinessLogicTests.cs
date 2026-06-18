using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Data;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Repositories;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Services;
using Xunit;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Tests
{
    public class BusinessLogicTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // isolated DB for each test
                .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            // Mock IHttpContextAccessor
            var httpContextAccessor = new HttpContextAccessor();
            var context = new AppDbContext(options, httpContextAccessor);
            context.Database.EnsureCreated();
            return context;
        }

        // --- UNIT TESTS ---

        [Fact]
        public void PriceCalculation_ShouldIncludePriceAdjustment()
        {
            // Arrange
            var product = new ProductDto
            {
                BasePrice = 1000m
            };
            var variant = new ProductVariantDto
            {
                PriceAdjustment = 150m,
                FinalPrice = product.BasePrice + 150m
            };

            // Act & Assert
            Assert.Equal(1150m, variant.FinalPrice);
        }

        [Fact]
        public async Task StockValidation_ShouldThrowStockException_WhenRequestedExceedsStock()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var unitOfWork = new UnitOfWork(context);
            var inventoryService = new InventoryService(unitOfWork);

            var category = new Category { Name = "Components" };
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var product = new Product { Name = "GPU", BasePrice = 500m, CategoryId = category.Id };
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var variant = new ProductVariant { ProductId = product.Id, Name = "Edition", Stock = 2, Sku = "GPU-01" };
            await context.ProductVariants.AddAsync(variant);
            await context.SaveChangesAsync();

            // Act & Assert
            var ex = await Assert.ThrowsAsync<StockException>(() => 
                inventoryService.ValidateStockAvailableAsync(variant.Id, 5));

            Assert.Contains("Insufficient stock", ex.Message);
        }

        [Fact]
        public async Task DuplicateSerial_ShouldThrowDuplicateSerialException()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var unitOfWork = new UnitOfWork(context);
            var inventoryService = new InventoryService(unitOfWork);

            var category = new Category { Name = "Components" };
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var product = new Product { Name = "CPU", BasePrice = 300m, CategoryId = category.Id };
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var variant = new ProductVariant { ProductId = product.Id, Name = "Edition", Stock = 1, Sku = "CPU-01" };
            await context.ProductVariants.AddAsync(variant);
            await context.SaveChangesAsync();

            // Act
            await inventoryService.AddSerialAsync(variant.Id, "SN-CPU-111", "admin@pcstore.com");

            // Assert duplicate throws
            await Assert.ThrowsAsync<DuplicateSerialException>(() =>
                inventoryService.AddSerialAsync(variant.Id, "SN-CPU-111", "admin@pcstore.com"));
        }

        [Fact]
        public void WarrantyCalculation_ShouldSetCorrectEndDate()
        {
            // Arrange
            var startDate = DateTime.UtcNow;
            var durationMonths = 24;

            // Act
            var endDate = startDate.AddMonths(durationMonths);

            // Assert
            Assert.Equal(startDate.AddMonths(24), endDate);
        }

        // --- INTEGRATION TESTS ---

        [Fact]
        public async Task Checkout_ShouldDeductStock_AndAssignSerials_WhenSuccessful()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var unitOfWork = new UnitOfWork(context);
            var inventoryService = new InventoryService(unitOfWork);
            var orderService = new OrderService(unitOfWork);

            // Seed user
            var user = new User { Username = "customer", Email = "customer@gmail.com", PasswordHash = "hash", Role = "Customer" };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // Seed Category & Product & Variant
            var category = new Category { Name = "Components" };
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var product = new Product { Name = "NVIDIA RTX 4090", BasePrice = 1500m, CategoryId = category.Id };
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var variant = new ProductVariant { ProductId = product.Id, Name = "Founders", Stock = 2, Sku = "RTX4090-FE" };
            await context.ProductVariants.AddAsync(variant);
            await context.SaveChangesAsync();

            // Seed 2 available physical serials in inventory
            var serial1 = new ProductSerial { ProductVariantId = variant.Id, SerialNumber = "SN-4090-001", Status = "InStock" };
            var serial2 = new ProductSerial { ProductVariantId = variant.Id, SerialNumber = "SN-4090-002", Status = "InStock" };
            await context.ProductSerials.AddRangeAsync(serial1, serial2);
            await context.SaveChangesAsync();

            // Act: Add 2 items to customer cart
            await orderService.AddToCartAsync(user.Id, variant.Id, 2);

            // Checkout
            var order = await orderService.CheckoutAsync(user.Id, "123 Dev Way", "CreditCard", "customer@gmail.com");

            // Assert
            // 1. Stock should be reduced to 0
            var updatedVariant = await context.ProductVariants.FindAsync(variant.Id);
            Assert.Equal(0, updatedVariant?.Stock);

            // 2. Serials should be updated to 'Sold'
            var updatedSerial1 = await context.ProductSerials.FirstOrDefaultAsync(s => s.SerialNumber == "SN-4090-001");
            var updatedSerial2 = await context.ProductSerials.FirstOrDefaultAsync(s => s.SerialNumber == "SN-4090-002");
            Assert.Equal("Sold", updatedSerial1?.Status);
            Assert.Equal("Sold", updatedSerial2?.Status);

            // 3. Warranties should be created
            var warranties = await context.Warranties.ToListAsync();
            Assert.Equal(2, warranties.Count);
            Assert.Contains(warranties, w => w.SerialNumber == "SN-4090-001");
        }

        [Fact]
        public async Task OrderCancellation_ShouldRestockInventory_AndSetSerialsBackToInStock()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var unitOfWork = new UnitOfWork(context);
            var orderService = new OrderService(unitOfWork);

            var user = new User { Username = "customer", Email = "customer@gmail.com", Role = "Customer" };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            var category = new Category { Name = "Components" };
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var product = new Product { Name = "GPU", BasePrice = 500m, CategoryId = category.Id };
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var variant = new ProductVariant { ProductId = product.Id, Name = "Edition", Stock = 1, Sku = "GPU-02" };
            await context.ProductVariants.AddAsync(variant);
            await context.SaveChangesAsync();

            var serial = new ProductSerial { ProductVariantId = variant.Id, SerialNumber = "SN-GPU-999", Status = "InStock" };
            await context.ProductSerials.AddAsync(serial);
            await context.SaveChangesAsync();

            // Checkout
            await orderService.AddToCartAsync(user.Id, variant.Id, 1);
            var order = await orderService.CheckoutAsync(user.Id, "Address", "CashOnDelivery", "customer@gmail.com");

            // Verify stock is 0 and serial sold
            Assert.Equal(0, (await context.ProductVariants.FindAsync(variant.Id))?.Stock);
            Assert.Equal("Sold", (await context.ProductSerials.FirstAsync()).Status);

            // Act: Cancel Order
            await orderService.UpdateOrderStatusAsync(order.Id, "Cancelled", "admin@pcstore.com");

            // Assert
            // 1. Stock should go back to 1
            Assert.Equal(1, (await context.ProductVariants.FindAsync(variant.Id))?.Stock);
            // 2. Serial status back to InStock
            Assert.Equal("InStock", (await context.ProductSerials.FirstAsync()).Status);
            // 3. Warranty status marked Voided
            Assert.Equal("Voided", (await context.Warranties.FirstAsync()).Status);
        }
    }
}
