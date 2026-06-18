using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Infrastructure.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> GetStockAsync(int variantId)
        {
            var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(variantId);
            return variant?.Stock ?? 0;
        }

        public async Task UpdateStockAsync(int variantId, int quantityChange, string userEmail)
        {
            var variantRepo = _unitOfWork.Repository<ProductVariant>();
            var variant = await variantRepo.GetByIdAsync(variantId);
            if (variant == null) throw new NotFoundException("Product variant not found.");

            variant.Stock += quantityChange;
            if (variant.Stock < 0) variant.Stock = 0;

            variantRepo.Update(variant);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ValidateStockAvailableAsync(int variantId, int requestedQty)
        {
            var variant = await _unitOfWork.Repository<ProductVariant>().GetByIdAsync(variantId);
            if (variant == null) throw new NotFoundException("Product variant not found.");

            if (variant.Stock < requestedQty)
            {
                throw new StockException($"Insufficient stock for '{variant.Name}'. Available: {variant.Stock}, Requested: {requestedQty}");
            }
        }

        public async Task<ProductSerial?> GetSerialByNumberAsync(string serialNumber)
        {
            return await _unitOfWork.Repository<ProductSerial>().Query()
                .FirstOrDefaultAsync(ps => ps.SerialNumber == serialNumber);
        }

        public async Task<IEnumerable<ProductSerial>> GetSerialsForVariantAsync(int variantId)
        {
            return await _unitOfWork.Repository<ProductSerial>().FindAsync(ps => ps.ProductVariantId == variantId);
        }

        public async Task<IEnumerable<ProductSerial>> GetAllSerialsAsync()
        {
            return await _unitOfWork.Repository<ProductSerial>().Query()
                .Include(ps => ps.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .ToListAsync();
        }

        public async Task AddSerialAsync(int variantId, string serialNumber, string userEmail)
        {
            // Verify unique serial constraints (Active and Soft-deleted)
            var serialRepo = _unitOfWork.Repository<ProductSerial>();
            var existingSerial = await serialRepo.Query()
                .IgnoreQueryFilters() // check all active and deleted to prevent collisions
                .FirstOrDefaultAsync(ps => ps.SerialNumber == serialNumber);

            if (existingSerial != null)
            {
                if (existingSerial.IsDeleted)
                {
                    // Restore it
                    existingSerial.IsDeleted = false;
                    existingSerial.Status = "InStock";
                    existingSerial.ProductVariantId = variantId;
                    await _unitOfWork.SaveChangesAsync();
                    
                    // Increment stock
                    await UpdateStockAsync(variantId, 1, userEmail);
                    return;
                }
                throw new DuplicateSerialException($"Serial number '{serialNumber}' already exists in system.");
            }

            var newSerial = new ProductSerial
            {
                ProductVariantId = variantId,
                SerialNumber = serialNumber,
                Status = "InStock"
            };

            await serialRepo.AddAsync(newSerial);
            await _unitOfWork.SaveChangesAsync();

            // Auto increment stock when serial is added
            await UpdateStockAsync(variantId, 1, userEmail);
        }

        public async Task DeleteSerialAsync(int id, string deletedBy)
        {
            var serialRepo = _unitOfWork.Repository<ProductSerial>();
            var serial = await serialRepo.GetByIdAsync(id);
            if (serial != null)
            {
                int variantId = serial.ProductVariantId;
                serialRepo.Remove(serial);
                await _unitOfWork.SaveChangesAsync();

                // Auto decrement stock when serial is removed
                await UpdateStockAsync(variantId, -1, deletedBy);
            }
        }

        public async Task UpdateSerialStatusAsync(string serialNumber, string status, string userEmail)
        {
            var serialRepo = _unitOfWork.Repository<ProductSerial>();
            var serial = await serialRepo.Query().FirstOrDefaultAsync(ps => ps.SerialNumber == serialNumber);
            if (serial == null) throw new NotFoundException("Serial number not found.");

            serial.Status = status;
            serialRepo.Update(serial);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProductVariant>> GetLowStockVariantsAsync(int threshold = 3)
        {
            return await _unitOfWork.Repository<ProductVariant>().Query()
                .Include(pv => pv.Product)
                .Where(pv => pv.Stock <= threshold)
                .ToListAsync();
        }
    }
}
