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
    public class WarrantyService : IWarrantyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WarrantyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<WarrantyDto?> GetWarrantyBySerialAsync(string serialNumber)
        {
            var warranty = await _unitOfWork.Repository<Warranty>().Query()
                .Include(w => w.OrderItem)
                .ThenInclude(oi => oi!.ProductVariant)
                .ThenInclude(v => v!.Product)
                .FirstOrDefaultAsync(w => w.SerialNumber == serialNumber);

            if (warranty == null) return null;

            return new WarrantyDto
            {
                Id = warranty.Id,
                OrderItemId = warranty.OrderItemId,
                ProductName = warranty.OrderItem?.ProductVariant?.Product?.Name ?? "Unknown Product",
                VariantName = warranty.OrderItem?.ProductVariant?.Name ?? "Unknown Variant",
                SerialNumber = warranty.SerialNumber,
                StartDate = warranty.StartDate,
                EndDate = warranty.EndDate,
                Status = warranty.Status
            };
        }

        public async Task<IEnumerable<WarrantyDto>> GetUserWarrantiesAsync(int userId)
        {
            var warranties = await _unitOfWork.Repository<Warranty>().Query()
                .Include(w => w.OrderItem)
                .ThenInclude(oi => oi!.Order)
                .Include(w => w.OrderItem)
                .ThenInclude(oi => oi!.ProductVariant)
                .ThenInclude(v => v!.Product)
                .Where(w => w.OrderItem!.Order!.UserId == userId)
                .ToListAsync();

            return warranties.Select(w => new WarrantyDto
            {
                Id = w.Id,
                OrderItemId = w.OrderItemId,
                ProductName = w.OrderItem?.ProductVariant?.Product?.Name ?? "Unknown Product",
                VariantName = w.OrderItem?.ProductVariant?.Name ?? "Unknown Variant",
                SerialNumber = w.SerialNumber,
                StartDate = w.StartDate,
                EndDate = w.EndDate,
                Status = w.Status
            });
        }

        public async Task<IEnumerable<WarrantyDto>> GetAllWarrantiesAsync()
        {
            var warranties = await _unitOfWork.Repository<Warranty>().Query()
                .Include(w => w.OrderItem)
                .ThenInclude(oi => oi!.ProductVariant)
                .ThenInclude(v => v!.Product)
                .ToListAsync();

            return warranties.Select(w => new WarrantyDto
            {
                Id = w.Id,
                OrderItemId = w.OrderItemId,
                ProductName = w.OrderItem?.ProductVariant?.Product?.Name ?? "Unknown Product",
                VariantName = w.OrderItem?.ProductVariant?.Name ?? "Unknown Variant",
                SerialNumber = w.SerialNumber,
                StartDate = w.StartDate,
                EndDate = w.EndDate,
                Status = w.Status
            });
        }

        public async Task CreateWarrantyAsync(int orderItemId, string serialNumber, int durationMonths)
        {
            var warranty = new Warranty
            {
                OrderItemId = orderItemId,
                SerialNumber = serialNumber,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(durationMonths),
                Status = "Active"
            };

            await _unitOfWork.Repository<Warranty>().AddAsync(warranty);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<WarrantyClaimDto> FileClaimAsync(string serialNumber, string description, string userEmail)
        {
            var warranty = await _unitOfWork.Repository<Warranty>().Query()
                .Include(w => w.OrderItem)
                .ThenInclude(oi => oi!.ProductVariant)
                .ThenInclude(v => v!.Product)
                .FirstOrDefaultAsync(w => w.SerialNumber == serialNumber);

            if (warranty == null)
                throw new NotFoundException("No active warranty record found for the provided serial number.");

            if (warranty.Status != "Active")
                throw new InvalidOperationException($"Warranty is not active. Current status: {warranty.Status}");

            if (warranty.EndDate < DateTime.UtcNow)
            {
                warranty.Status = "Expired";
                _unitOfWork.Repository<Warranty>().Update(warranty);
                await _unitOfWork.SaveChangesAsync();
                throw new InvalidOperationException("The warranty period for this product has expired.");
            }

            var claim = new WarrantyClaim
            {
                WarrantyId = warranty.Id,
                ClaimDate = DateTime.UtcNow,
                Description = description,
                Status = "Pending"
            };

            await _unitOfWork.Repository<WarrantyClaim>().AddAsync(claim);
            await _unitOfWork.SaveChangesAsync();

            return new WarrantyClaimDto
            {
                Id = claim.Id,
                WarrantyId = claim.WarrantyId,
                SerialNumber = warranty.SerialNumber,
                ProductName = warranty.OrderItem?.ProductVariant?.Product?.Name ?? "",
                VariantName = warranty.OrderItem?.ProductVariant?.Name ?? "",
                CustomerEmail = userEmail,
                ClaimDate = claim.ClaimDate,
                Description = claim.Description,
                Status = claim.Status
            };
        }

        public async Task<IEnumerable<WarrantyClaimDto>> GetClaimsAsync()
        {
            var claims = await _unitOfWork.Repository<WarrantyClaim>().Query()
                .Include(c => c.Warranty)
                .ThenInclude(w => w!.OrderItem)
                .ThenInclude(oi => oi!.Order)
                .ThenInclude(o => o!.User)
                .Include(c => c.Warranty)
                .ThenInclude(w => w!.OrderItem)
                .ThenInclude(oi => oi!.ProductVariant)
                .ThenInclude(v => v!.Product)
                .OrderByDescending(c => c.ClaimDate)
                .ToListAsync();

            return claims.Select(c => new WarrantyClaimDto
            {
                Id = c.Id,
                WarrantyId = c.WarrantyId,
                SerialNumber = c.Warranty?.SerialNumber ?? string.Empty,
                ProductName = c.Warranty?.OrderItem?.ProductVariant?.Product?.Name ?? string.Empty,
                VariantName = c.Warranty?.OrderItem?.ProductVariant?.Name ?? string.Empty,
                CustomerEmail = c.Warranty?.OrderItem?.Order?.User?.Email ?? string.Empty,
                ClaimDate = c.ClaimDate,
                Description = c.Description,
                Status = c.Status,
                ResolutionNotes = c.ResolutionNotes
            });
        }

        public async Task<IEnumerable<WarrantyClaimDto>> GetUserClaimsAsync(int userId)
        {
            var claims = await _unitOfWork.Repository<WarrantyClaim>().Query()
                .Include(c => c.Warranty)
                .ThenInclude(w => w!.OrderItem)
                .ThenInclude(oi => oi!.Order)
                .Include(c => c.Warranty)
                .ThenInclude(w => w!.OrderItem)
                .ThenInclude(oi => oi!.ProductVariant)
                .ThenInclude(v => v!.Product)
                .Where(c => c.Warranty!.OrderItem!.Order!.UserId == userId)
                .OrderByDescending(c => c.ClaimDate)
                .ToListAsync();

            return claims.Select(c => new WarrantyClaimDto
            {
                Id = c.Id,
                WarrantyId = c.WarrantyId,
                SerialNumber = c.Warranty?.SerialNumber ?? string.Empty,
                ProductName = c.Warranty?.OrderItem?.ProductVariant?.Product?.Name ?? string.Empty,
                VariantName = c.Warranty?.OrderItem?.ProductVariant?.Name ?? string.Empty,
                CustomerEmail = c.Warranty?.OrderItem?.Order?.User?.Email ?? string.Empty,
                ClaimDate = c.ClaimDate,
                Description = c.Description,
                Status = c.Status,
                ResolutionNotes = c.ResolutionNotes
            });
        }

        public async Task<WarrantyClaimDto> UpdateClaimStatusAsync(int claimId, string status, string? resolutionNotes, string userEmail)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var claimRepo = _unitOfWork.Repository<WarrantyClaim>();
                var claim = await claimRepo.Query()
                    .Include(c => c.Warranty)
                    .ThenInclude(w => w!.OrderItem)
                    .ThenInclude(oi => oi!.ProductVariant)
                    .FirstOrDefaultAsync(c => c.Id == claimId);

                if (claim == null) throw new NotFoundException("Warranty claim not found.");

                claim.Status = status;
                claim.ResolutionNotes = resolutionNotes;
                claimRepo.Update(claim);

                // If claim is approved and a "Replaced" resolution is selected:
                if (status == "Replaced" && claim.Warranty != null)
                {
                    var serialRepo = _unitOfWork.Repository<ProductSerial>();
                    var variantRepo = _unitOfWork.Repository<ProductVariant>();

                    // 1. Mark defective serial as Defective
                    var defectiveSerial = await serialRepo.Query().FirstOrDefaultAsync(s => s.SerialNumber == claim.Warranty.SerialNumber);
                    if (defectiveSerial != null)
                    {
                        defectiveSerial.Status = "Defective";
                        serialRepo.Update(defectiveSerial);
                    }

                    // 2. Find a new replacement serial of the SAME variant
                    int variantId = claim.Warranty.OrderItem!.ProductVariantId;
                    var replacementSerial = await serialRepo.Query()
                        .FirstOrDefaultAsync(s => s.ProductVariantId == variantId && s.Status == "InStock");

                    if (replacementSerial == null)
                        throw new StockException("No replacement items of the same model are currently available in stock. Stock registration is required.");

                    // 3. Mark replacement serial as Sold
                    replacementSerial.Status = "Sold";
                    serialRepo.Update(replacementSerial);

                    // 4. Update product variant stock (decreased by 1 because we gave away a replacement from stock!)
                    var variant = await variantRepo.GetByIdAsync(variantId);
                    if (variant != null)
                    {
                        variant.Stock -= 1;
                        if (variant.Stock < 0) variant.Stock = 0;
                        variantRepo.Update(variant);
                    }

                    // 5. Void the old warranty
                    claim.Warranty.Status = "Claimed";
                    _unitOfWork.Repository<Warranty>().Update(claim.Warranty);

                    // 6. Create a new Warranty for the new replacement serial number
                    var newWarranty = new Warranty
                    {
                        OrderItemId = claim.Warranty.OrderItemId,
                        SerialNumber = replacementSerial.SerialNumber,
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(24), // New 24 months protection
                        Status = "Active"
                    };
                    await _unitOfWork.Repository<Warranty>().AddAsync(newWarranty);
                }
                else if (status == "Repaired" && claim.Warranty != null)
                {
                    // Repair doesn't swap serial. Just reactivate original warranty
                    claim.Warranty.Status = "Active";
                    _unitOfWork.Repository<Warranty>().Update(claim.Warranty);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Retrieve updated claim details for return
                var updatedClaim = await claimRepo.Query()
                    .Include(c => c.Warranty)
                    .ThenInclude(w => w!.OrderItem)
                    .ThenInclude(oi => oi!.Order)
                    .ThenInclude(o => o!.User)
                    .Include(c => c.Warranty)
                    .ThenInclude(w => w!.OrderItem)
                    .ThenInclude(oi => oi!.ProductVariant)
                    .ThenInclude(v => v!.Product)
                    .FirstAsync(c => c.Id == claimId);

                return new WarrantyClaimDto
                {
                    Id = updatedClaim.Id,
                    WarrantyId = updatedClaim.WarrantyId,
                    SerialNumber = updatedClaim.Warranty?.SerialNumber ?? string.Empty,
                    ProductName = updatedClaim.Warranty?.OrderItem?.ProductVariant?.Product?.Name ?? string.Empty,
                    VariantName = updatedClaim.Warranty?.OrderItem?.ProductVariant?.Name ?? string.Empty,
                    CustomerEmail = updatedClaim.Warranty?.OrderItem?.Order?.User?.Email ?? string.Empty,
                    ClaimDate = updatedClaim.ClaimDate,
                    Description = updatedClaim.Description,
                    Status = updatedClaim.Status,
                    ResolutionNotes = updatedClaim.ResolutionNotes
                };
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
