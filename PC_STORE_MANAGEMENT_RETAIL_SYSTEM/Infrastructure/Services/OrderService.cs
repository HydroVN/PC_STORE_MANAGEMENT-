using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // --- Cart Operations ---
        public async Task<IEnumerable<CartItemDto>> GetCartAsync(int userId)
        {
            return await _unitOfWork.Repository<CartItem>().Query()
                .Include(c => c.ProductVariant)
                .ThenInclude(v => v!.Product)
                .Where(c => c.UserId == userId)
                .Select(c => new CartItemDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    ProductVariantId = c.ProductVariantId,
                    Sku = c.ProductVariant!.Sku,
                    ProductName = c.ProductVariant.Product!.Name,
                    VariantName = c.ProductVariant.Name,
                    ImageUrl = c.ProductVariant.Product.ImageUrl,
                    Price = c.ProductVariant.Product.BasePrice + c.ProductVariant.PriceAdjustment,
                    Quantity = c.Quantity,
                    AvailableStock = c.ProductVariant.Stock
                })
                .ToListAsync();
        }

        public async Task AddToCartAsync(int userId, int variantId, int quantity)
        {
            var cartRepo = _unitOfWork.Repository<CartItem>();
            var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(variantId);
            if (variant == null) throw new NotFoundException("Product variant not found.");

            var existingItem = await cartRepo.Query()
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductVariantId == variantId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                if (existingItem.Quantity > variant.Stock)
                    existingItem.Quantity = variant.Stock; // Cap at available stock
                
                if (existingItem.Quantity <= 0)
                    cartRepo.Remove(existingItem);
                else
                    cartRepo.Update(existingItem);
            }
            else
            {
                if (quantity > 0)
                {
                    var newItem = new CartItem
                    {
                        UserId = userId,
                        ProductVariantId = variantId,
                        Quantity = Math.Min(quantity, variant.Stock)
                    };
                    await cartRepo.AddAsync(newItem);
                }
            }
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateCartQuantityAsync(int userId, int variantId, int quantity)
        {
            var cartRepo = _unitOfWork.Repository<CartItem>();
            var item = await cartRepo.Query()
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductVariantId == variantId);

            if (item != null)
            {
                var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(variantId);
                if (variant == null) throw new NotFoundException("Variant not found.");

                item.Quantity = quantity;
                if (item.Quantity > variant.Stock)
                    item.Quantity = variant.Stock;

                if (item.Quantity <= 0)
                    cartRepo.Remove(item);
                else
                    cartRepo.Update(item);

                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task RemoveFromCartAsync(int userId, int variantId)
        {
            var cartRepo = _unitOfWork.Repository<CartItem>();
            var item = await cartRepo.Query()
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductVariantId == variantId);

            if (item != null)
            {
                cartRepo.Remove(item);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            var cartRepo = _unitOfWork.Repository<CartItem>();
            var items = await cartRepo.FindAsync(c => c.UserId == userId);
            cartRepo.RemoveRange(items);
            await _unitOfWork.SaveChangesAsync();
        }

        // --- Checkout & Transactions ---
        public async Task<OrderDto> CheckoutAsync(int userId, string shippingAddress, string paymentMethod, string userEmail)
        {
            var cartItems = await _unitOfWork.Repository<CartItem>().Query()
                .Include(c => c.ProductVariant)
                .ThenInclude(v => v!.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (cartItems.Count == 0)
                throw new InvalidOperationException("Cannot checkout an empty cart.");

            // Start Database Transaction
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var orderItems = new List<OrderItem>();
                decimal totalAmount = 0;

                var variantRepo = _unitOfWork.Repository<ProductVariant>();
                var serialRepo = _unitOfWork.Repository<ProductSerial>();

                foreach (var item in cartItems)
                {
                    var variant = await variantRepo.Query()
                        .Include(v => v.Product)
                        .FirstOrDefaultAsync(v => v.Id == item.ProductVariantId);

                    if (variant == null)
                        throw new NotFoundException($"Product variant not found for item: {item.ProductVariantId}");

                    // 1. Stock availability validation
                    if (variant.Stock < item.Quantity)
                        throw new StockException($"Stock changed for item '{variant.Name}'. Available: {variant.Stock}, Requested: {item.Quantity}");

                    // 2. Concurrency check + decrement stock
                    variant.Stock -= item.Quantity;
                    variantRepo.Update(variant);

                    // 3. Claim serial numbers from stock
                    // High value hardware is always serialized. Let's retrieve available serials
                    var availableSerials = await serialRepo.Query()
                        .Where(ps => ps.ProductVariantId == variant.Id && ps.Status == "InStock")
                        .Take(item.Quantity)
                        .ToListAsync();

                    if (availableSerials.Count < item.Quantity)
                        throw new StockException($"Not enough unique serial numbers registered in stock for item '{variant.Name}'. Please contact system administrator.");

                    decimal unitPrice = (variant.Product?.BasePrice ?? 0) + variant.PriceAdjustment;
                    totalAmount += unitPrice * item.Quantity;

                    for (int i = 0; i < item.Quantity; i++)
                    {
                        var serial = availableSerials[i];
                        serial.Status = "Sold";
                        serialRepo.Update(serial);

                        var orderItem = new OrderItem
                        {
                            ProductVariantId = variant.Id,
                            AssignedSerial = serial.SerialNumber,
                            Price = unitPrice
                        };
                        orderItems.Add(orderItem);
                    }
                }

                // 4. Create Order
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.UtcNow,
                    TotalAmount = totalAmount,
                    Status = "Paid", // Auto mark as paid for simulation
                    ShippingAddress = shippingAddress,
                    PaymentMethod = paymentMethod,
                    OrderItems = orderItems
                };

                await _unitOfWork.Repository<Order>().AddAsync(order);

                // 5. Clear Cart
                var cartRepo = _unitOfWork.Repository<CartItem>();
                cartRepo.RemoveRange(cartItems);

                // 6. Save changes (this is where optimistic locking concurrency check rowversion takes place!)
                await _unitOfWork.SaveChangesAsync();

                // 7. Initialize warranty periods
                var warrantyRepo = _unitOfWork.Repository<Warranty>();
                foreach (var oi in orderItems)
                {
                    if (!string.IsNullOrEmpty(oi.AssignedSerial))
                    {
                        var warranty = new Warranty
                        {
                            OrderItemId = oi.Id,
                            SerialNumber = oi.AssignedSerial,
                            StartDate = DateTime.UtcNow,
                            EndDate = DateTime.UtcNow.AddMonths(24), // 2 year standard warranty
                            Status = "Active"
                        };
                        await warrantyRepo.AddAsync(warranty);
                    }
                }
                await _unitOfWork.SaveChangesAsync();

                // Commit transaction
                await _unitOfWork.CommitTransactionAsync();

                return new OrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    ShippingAddress = order.ShippingAddress,
                    PaymentMethod = order.PaymentMethod,
                    OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                    {
                        Id = oi.Id,
                        ProductVariantId = oi.ProductVariantId,
                        Sku = oi.ProductVariant?.Sku ?? string.Empty,
                        ProductName = oi.ProductVariant?.Product?.Name ?? string.Empty,
                        VariantName = oi.ProductVariant?.Name ?? string.Empty,
                        AssignedSerial = oi.AssignedSerial,
                        Price = oi.Price
                    }).ToList()
                };
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw new ConcurrencyException("Another checkout operation updated stock levels at the same time. Please refresh your cart and try again.", ex);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId)
        {
            var order = await _unitOfWork.Repository<Order>().Query()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                .ThenInclude(v => v!.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return null;

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                Username = order.User?.Username ?? string.Empty,
                UserEmail = order.User?.Email ?? string.Empty,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                PaymentMethod = order.PaymentMethod,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductVariantId = oi.ProductVariantId,
                    Sku = oi.ProductVariant?.Sku ?? string.Empty,
                    ProductName = oi.ProductVariant?.Product?.Name ?? string.Empty,
                    VariantName = oi.ProductVariant?.Name ?? string.Empty,
                    AssignedSerial = oi.AssignedSerial,
                    Price = oi.Price
                }).ToList()
            };
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _unitOfWork.Repository<Order>().Query()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                .ThenInclude(v => v!.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                ShippingAddress = o.ShippingAddress,
                PaymentMethod = o.PaymentMethod,
                OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductVariantId = oi.ProductVariantId,
                    Sku = oi.ProductVariant?.Sku ?? string.Empty,
                    ProductName = oi.ProductVariant?.Product?.Name ?? string.Empty,
                    VariantName = oi.ProductVariant?.Name ?? string.Empty,
                    AssignedSerial = oi.AssignedSerial,
                    Price = oi.Price
                }).ToList()
            });
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.Repository<Order>().Query()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                .ThenInclude(v => v!.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                Username = o.User?.Username ?? string.Empty,
                UserEmail = o.User?.Email ?? string.Empty,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                ShippingAddress = o.ShippingAddress,
                PaymentMethod = o.PaymentMethod,
                OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductVariantId = oi.ProductVariantId,
                    Sku = oi.ProductVariant?.Sku ?? string.Empty,
                    ProductName = oi.ProductVariant?.Product?.Name ?? string.Empty,
                    VariantName = oi.ProductVariant?.Name ?? string.Empty,
                    AssignedSerial = oi.AssignedSerial,
                    Price = oi.Price
                }).ToList()
            });
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(int orderId, string status, string userEmail)
        {
            var orderRepo = _unitOfWork.Repository<Order>();
            var order = await orderRepo.Query()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) throw new NotFoundException("Order not found.");

            string oldStatus = order.Status;
            order.Status = status;
            orderRepo.Update(order);

            // Handle Cancellation: Restock inventory & release serials
            if (status == "Cancelled" && oldStatus != "Cancelled")
            {
                var variantRepo = _unitOfWork.Repository<ProductVariant>();
                var serialRepo = _unitOfWork.Repository<ProductSerial>();
                var warrantyRepo = _unitOfWork.Repository<Warranty>();

                foreach (var item in order.OrderItems)
                {
                    // 1. Restock variant
                    var variant = await variantRepo.GetByIdAsync(item.ProductVariantId);
                    if (variant != null)
                    {
                        variant.Stock += 1;
                        variantRepo.Update(variant);
                    }

                    // 2. Put serial back in stock
                    if (!string.IsNullOrEmpty(item.AssignedSerial))
                    {
                        var serial = await serialRepo.Query().FirstOrDefaultAsync(s => s.SerialNumber == item.AssignedSerial);
                        if (serial != null)
                        {
                            serial.Status = "InStock";
                            serialRepo.Update(serial);
                        }

                        // 3. Void warranty
                        var warranty = await warrantyRepo.Query().FirstOrDefaultAsync(w => w.SerialNumber == item.AssignedSerial);
                        if (warranty != null)
                        {
                            warranty.Status = "Voided";
                            warrantyRepo.Update(warranty);
                        }
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return (await GetOrderByIdAsync(orderId))!;
        }

        // --- Dashboard Analytics ---
        public async Task<AnalyticsDto> GetDashboardAnalyticsAsync()
        {
            var orders = await _unitOfWork.Repository<Order>().Query().Include(o => o.User).ToListAsync();
            var orderItems = await _unitOfWork.Repository<OrderItem>().Query()
                .Include(oi => oi.ProductVariant)
                .ThenInclude(v => v!.Product)
                .ToListAsync();
            var warranties = await _unitOfWork.Repository<Warranty>().Query().ToListAsync();
            var variants = await _unitOfWork.Repository<ProductVariant>().Query().Include(v => v.Product).ToListAsync();

            decimal totalRevenue = orders.Where(o => o.Status != "Cancelled").Sum(o => o.TotalAmount);
            int pendingOrders = orders.Count(o => o.Status == "Pending" || o.Status == "Processing");
            int activeWarranties = warranties.Count(w => w.Status == "Active");

            // Revenue by day (last 7 days)
            var revenueByDay = orders.Where(o => o.Status != "Cancelled" && o.OrderDate >= DateTime.UtcNow.AddDays(-7))
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new RevenueDataPoint
                {
                    Period = g.Key.ToString("yyyy-MM-dd"),
                    Revenue = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(dp => dp.Period)
                .ToList();

            // Revenue by month
            var revenueByMonth = orders.Where(o => o.Status != "Cancelled")
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new RevenueDataPoint
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Revenue = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(dp => dp.Period)
                .ToList();

            // Best sellers
            var bestSellers = orderItems.Where(oi => oi.Order?.Status != "Cancelled")
                .GroupBy(oi => new { oi.ProductVariantId, oi.ProductVariant?.Sku, oi.ProductVariant?.Product?.Name })
                .Select(g => new BestSellerProduct
                {
                    ProductName = g.Key.Name ?? "Unknown Product",
                    Sku = g.Key.Sku ?? "Unknown SKU",
                    UnitsSold = g.Count(),
                    TotalRevenue = g.Sum(oi => oi.Price)
                })
                .OrderByDescending(bs => bs.UnitsSold)
                .Take(5)
                .ToList();

            // Inventory counts
            var totalProducts = await _unitOfWork.Repository<Product>().Query().CountAsync();
            var inventorySummary = new InventoryStatusSummary
            {
                TotalProducts = totalProducts,
                TotalVariants = variants.Count,
                LowStockCount = variants.Count(v => v.Stock > 0 && v.Stock <= 3),
                OutOfStockCount = variants.Count(v => v.Stock == 0)
            };

            var recentPending = orders.Where(o => o.Status == "Pending" || o.Status == "Processing")
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    Username = o.User?.Username ?? "Guest",
                    UserEmail = o.User?.Email ?? "",
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status
                })
                .ToList();

            return new AnalyticsDto
            {
                TotalRevenue = totalRevenue,
                PendingOrdersCount = pendingOrders,
                ActiveWarrantiesCount = activeWarranties,
                RevenueByDay = revenueByDay,
                RevenueByMonth = revenueByMonth,
                BestSellers = bestSellers,
                InventorySummary = inventorySummary,
                RecentPendingOrders = recentPending
            };
        }
    }
}
