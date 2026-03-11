using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Entities;
using VehicleService.Domain.Enums;

namespace VehicleService.Domain.Interfaces
{
    public interface IVehicleRepository
    {
        Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Vehicle?> GetByRegistrationAsync(string reg, CancellationToken ct = default);
        Task<bool> RegistrationExistsAsync(string reg, CancellationToken ct = default);
        Task<IReadOnlyList<Vehicle>> GetAvailableAsync(CancellationToken ct = default);

        Task<(IEnumerable<Vehicle> Items, int TotalCount)> GetPagedAsync(
            int page, int size,
            VehicleStatus? status,
            VehicleType? type,
            string? search,
            CancellationToken ct = default);

        Task AddAsync(Vehicle vehicle, CancellationToken ct = default);
        void Update(Vehicle vehicle);
        void Remove(Vehicle vehicle);
    }
}
