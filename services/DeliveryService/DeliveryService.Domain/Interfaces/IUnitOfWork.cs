using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IDeliveryRepository Deliveries { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
