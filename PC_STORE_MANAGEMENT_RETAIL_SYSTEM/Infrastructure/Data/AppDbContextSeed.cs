using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Security;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Data
{
    public static class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            // Seed Users if empty
            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@pcstore.com",
                    PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                    Role = "Administrator"
                };

                var employee = new User
                {
                    Username = "nhanvien",
                    Email = "nhanvien@pcstore.com",
                    PasswordHash = PasswordHasher.HashPassword("Employee@123"),
                    Role = "Employee"
                };

                var customer = new User
                {
                    Username = "khachhang",
                    Email = "khachhang@gmail.com",
                    PasswordHash = PasswordHasher.HashPassword("Customer@123"),
                    Role = "Customer"
                };

                await context.Users.AddRangeAsync(admin, employee, customer);
                await context.SaveChangesAsync();
            }

            // Seed Categories if empty
            if (!context.Categories.Any())
            {
                var components = new Category { Name = "Linh Kiện Máy Tính" };
                var peripherals = new Category { Name = "Thiết Bị Ngoại Vi" };
                var systems = new Category { Name = "Hệ Thống PC" };

                await context.Categories.AddRangeAsync(components, peripherals, systems);
                await context.SaveChangesAsync();

                var cpus = new Category { Name = "Bộ Vi Xử Lý (CPU)", ParentCategoryId = components.Id };
                var gpus = new Category { Name = "Card Đồ Họa (GPU)", ParentCategoryId = components.Id };
                var ram = new Category { Name = "Bộ Nhớ Trong (RAM)", ParentCategoryId = components.Id };
                var monitors = new Category { Name = "Màn Màn Hình Máy Tính", ParentCategoryId = peripherals.Id };
                var prebuilt = new Category { Name = "PC Gaming Đồ Họa", ParentCategoryId = systems.Id };

                await context.Categories.AddRangeAsync(cpus, gpus, ram, monitors, prebuilt);
                await context.SaveChangesAsync();
            }

            // Seed Products if empty
            if (!context.Products.Any())
            {
                var cpusId = context.Categories.First(c => c.Name == "Bộ Vi Xử Lý (CPU)").Id;
                var gpusId = context.Categories.First(c => c.Name == "Card Đồ Họa (GPU)").Id;
                var monitorsId = context.Categories.First(c => c.Name == "Màn Màn Hình Máy Tính").Id;

                var cpu = new Product
                {
                    Name = "Intel Core i9-13900K",
                    Description = "Bộ vi xử lý máy tính để bàn hiệu năng cực cao với 24 nhân (8 P-core + 16 E-core) và xung nhịp tối đa lên tới 5.8 GHz.",
                    BasePrice = 589.00m,
                    CategoryId = cpusId,
                    ImageUrl = "https://images.unsplash.com/photo-1591488320449-011701bb6704?auto=format&fit=crop&w=400&q=80"
                };

                var gpu = new Product
                {
                    Name = "NVIDIA GeForce RTX 4090",
                    Description = "Card đồ họa GeForce tối thượng. Mang lại bước nhảy vọt khổng lồ về hiệu năng, hiệu quả năng lượng và đồ họa được hỗ trợ bởi AI.",
                    BasePrice = 1599.00m,
                    CategoryId = gpusId,
                    ImageUrl = "https://images.unsplash.com/photo-1591488320449-011701bb6704?auto=format&fit=crop&w=400&q=80"
                };

                var monitor = new Product
                {
                    Name = "ASUS ROG Swift PG279QM",
                    Description = "Màn hình chơi game Fast IPS 27-inch QHD (2560 x 1440) với tần số quét 240 Hz và thời gian phản hồi 1 ms siêu nhanh.",
                    BasePrice = 699.00m,
                    CategoryId = monitorsId,
                    ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=400&q=80"
                };

                await context.Products.AddRangeAsync(cpu, gpu, monitor);
                await context.SaveChangesAsync();

                // Seed Variants
                var cpuVar1 = new ProductVariant
                {
                    ProductId = cpu.Id,
                    Sku = "CPU-INT-I913900K-BOX",
                    Name = "Phiên Bản Hộp Chính Hãng",
                    PriceAdjustment = 0.00m,
                    Stock = 5
                };

                var cpuVar2 = new ProductVariant
                {
                    ProductId = cpu.Id,
                    Sku = "CPU-INT-I913900K-OEM",
                    Name = "Phiên Bản Tray OEM (Không Hộp)",
                    PriceAdjustment = -30.00m,
                    Stock = 3
                };

                var gpuVar1 = new ProductVariant
                {
                    ProductId = gpu.Id,
                    Sku = "GPU-NV-RTX4090-FE",
                    Name = "Phiên Bản Founders Edition",
                    PriceAdjustment = 0.00m,
                    Stock = 3
                };

                var gpuVar2 = new ProductVariant
                {
                    ProductId = gpu.Id,
                    Sku = "GPU-AS-RTX4090-ROG",
                    Name = "ASUS ROG Strix OC Siêu Khủng",
                    PriceAdjustment = 250.00m,
                    Stock = 4
                };

                var monVar1 = new ProductVariant
                {
                    ProductId = monitor.Id,
                    Sku = "MON-AS-PG279QM",
                    Name = "Màu Đen Nhám Tiêu Chuẩn",
                    PriceAdjustment = 0.00m,
                    Stock = 10
                };

                await context.ProductVariants.AddRangeAsync(cpuVar1, cpuVar2, gpuVar1, gpuVar2, monVar1);
                await context.SaveChangesAsync();

                // Seed Serials for variants to support checkout assignments
                await context.ProductSerials.AddRangeAsync(
                    new ProductSerial { ProductVariantId = cpuVar1.Id, SerialNumber = "SN-CPU-I9BOX-001", Status = "InStock" },
                    new ProductSerial { ProductVariantId = cpuVar1.Id, SerialNumber = "SN-CPU-I9BOX-002", Status = "InStock" },
                    new ProductSerial { ProductVariantId = cpuVar1.Id, SerialNumber = "SN-CPU-I9BOX-003", Status = "InStock" },
                    new ProductSerial { ProductVariantId = cpuVar1.Id, SerialNumber = "SN-CPU-I9BOX-004", Status = "InStock" },
                    new ProductSerial { ProductVariantId = cpuVar1.Id, SerialNumber = "SN-CPU-I9BOX-005", Status = "InStock" },

                    new ProductSerial { ProductVariantId = cpuVar2.Id, SerialNumber = "SN-CPU-I9OEM-001", Status = "InStock" },
                    new ProductSerial { ProductVariantId = cpuVar2.Id, SerialNumber = "SN-CPU-I9OEM-002", Status = "InStock" },
                    new ProductSerial { ProductVariantId = cpuVar2.Id, SerialNumber = "SN-CPU-I9OEM-003", Status = "InStock" },

                    new ProductSerial { ProductVariantId = gpuVar1.Id, SerialNumber = "SN-GPU-4090FE-001", Status = "InStock" },
                    new ProductSerial { ProductVariantId = gpuVar1.Id, SerialNumber = "SN-GPU-4090FE-002", Status = "InStock" },
                    new ProductSerial { ProductVariantId = gpuVar1.Id, SerialNumber = "SN-GPU-4090FE-003", Status = "InStock" },

                    new ProductSerial { ProductVariantId = gpuVar2.Id, SerialNumber = "SN-GPU-4090ROG-001", Status = "InStock" },
                    new ProductSerial { ProductVariantId = gpuVar2.Id, SerialNumber = "SN-GPU-4090ROG-002", Status = "InStock" },
                    new ProductSerial { ProductVariantId = gpuVar2.Id, SerialNumber = "SN-GPU-4090ROG-003", Status = "InStock" },
                    new ProductSerial { ProductVariantId = gpuVar2.Id, SerialNumber = "SN-GPU-4090ROG-004", Status = "InStock" },

                    new ProductSerial { ProductVariantId = monVar1.Id, SerialNumber = "SN-MON-ROG270-001", Status = "InStock" },
                    new ProductSerial { ProductVariantId = monVar1.Id, SerialNumber = "SN-MON-ROG270-002", Status = "InStock" },
                    new ProductSerial { ProductVariantId = monVar1.Id, SerialNumber = "SN-MON-ROG270-003", Status = "InStock" },
                    new ProductSerial { ProductVariantId = monVar1.Id, SerialNumber = "SN-MON-ROG270-004", Status = "InStock" },
                    new ProductSerial { ProductVariantId = monVar1.Id, SerialNumber = "SN-MON-ROG270-005", Status = "InStock" }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
