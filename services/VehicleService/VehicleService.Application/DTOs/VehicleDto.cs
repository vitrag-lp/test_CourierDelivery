using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Enums;

namespace VehicleService.Application.DTOs
{
    public record VehicleDto(
        Guid Id,
        string RegistrationNumber,
        string Name,
        VehicleType Type,
        decimal MaxSpeed,
        decimal MaxCarriableWeight,
        VehicleStatus Status,
        bool IsAvailable,
        Guid? CurrentPackageId,
        DateTime? AssignedAt,
        DateTime? ExpectedFreeAt,
        string? Notes,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        IEnumerable<VehicleAvailabilityHistoryDto> History
    );

    public record AvailableVehicleDto(
        Guid Id,
        string Name,
        decimal MaxSpeed,
        decimal MaxCarriableWeight,
        bool IsAvailable
    );

    public record VehicleAvailabilityHistoryDto(
        Guid Id,
        VehicleStatus Status,
        string Reason,
        DateTime ChangedAt
    );
}
