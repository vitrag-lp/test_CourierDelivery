using DeliveryService.Domain.Entities;
using DeliveryService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Interfaces
{
    public interface IDeliveryRepository
    {
        Task<DeliveryRecord?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<DeliveryRecord?> GetByPackageIdAsync(Guid packageId, CancellationToken ct = default);
        Task<(IEnumerable<DeliveryRecord> Items, int TotalCount)> GetPagedAsync(
            int page, int size,
            DeliveryStatus? status, Guid? vehicleId,
            CancellationToken ct = default);
        Task AddAsync(DeliveryRecord record, CancellationToken ct = default);
        void Update(DeliveryRecord record);
    }
}
