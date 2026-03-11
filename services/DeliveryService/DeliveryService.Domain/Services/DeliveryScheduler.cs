using DeliveryService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Services
{
    public static class DeliveryScheduler
    {
        /// <summary>
        /// Business hours window (UTC).  Deliveries are only scheduled within this window.
        /// </summary>
        public const int BusinessStartHour = 8;
        public const int BusinessEndHour = 20;

        public static DeliveryScheduleResult Schedule(
            decimal packageWeight,
            decimal distance,
            IEnumerable<AvailableVehicle> availableVehicles)
        {
            if (availableVehicles is null) throw new ArgumentNullException(nameof(availableVehicles));

            // Step 1 — filter vehicles capable of carrying the package
            var eligible = availableVehicles
                .Where(v => v.MaxCarriableWeight >= packageWeight && v.MaxSpeed > 0)
                .ToList();

            if (eligible.Count == 0)
                return DeliveryScheduleResult.NoVehicleAvailable(distance);

            // Step 2 — pick the vehicle that minimises ETA (tie-break: more capacity)
            var best = eligible
                .OrderBy(v => distance / v.MaxSpeed)         // lowest travel time first
                .ThenByDescending(v => v.MaxCarriableWeight) // tie-break: more capacity
                .First();

            // Step 3 — calculate travel hours
            var travelHours = (double)(distance / best.MaxSpeed);

            // Step 4 — compute estimated delivery in business hours
            var estimated = NextBusinessSlot(DateTime.UtcNow.AddHours(travelHours));

            return DeliveryScheduleResult.Scheduled(
                best.VehicleId, best.VehicleName,
                best.MaxSpeed, best.MaxCarriableWeight,
                distance, estimated);
        }

        // ── Helpers ───────────────────────────────────────────────────────────────

        /// <summary>
        /// Rounds a UTC datetime up to the next available business slot.
        /// If the calculated arrival falls outside 08:00–20:00 on a weekday it
        /// advances to 08:00 on the next valid business day.
        /// </summary>
        private static DateTime NextBusinessSlot(DateTime utc)
        {
            var dt = utc;

            // Round up to the next full hour
            if (dt.Minute > 0 || dt.Second > 0 || dt.Millisecond > 0)
                dt = dt.AddHours(1).Date + TimeSpan.FromHours(dt.AddHours(1).Hour);

            // Advance until we land inside business hours on a weekday
            for (int safety = 0; safety < 14; safety++)
            {
                if (dt.DayOfWeek == DayOfWeek.Sunday)
                {
                    dt = dt.Date.AddDays(1).AddHours(BusinessStartHour);
                    continue;
                }
                if (dt.Hour < BusinessStartHour)
                {
                    dt = dt.Date.AddHours(BusinessStartHour);
                    continue;
                }
                if (dt.Hour >= BusinessEndHour)
                {
                    dt = dt.Date.AddDays(1).AddHours(BusinessStartHour);
                    continue;
                }
                break; // within business hours
            }

            return dt;
        }
    }
}
