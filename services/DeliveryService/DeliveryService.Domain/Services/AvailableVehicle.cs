using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Services
{
    public sealed record AvailableVehicle(
     Guid VehicleId,
     string VehicleName,
     decimal MaxSpeed,           // km/h
     decimal MaxCarriableWeight  // kg
 );
}
