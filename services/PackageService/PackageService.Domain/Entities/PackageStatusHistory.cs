using PackageService.Domain.Enums;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Entities
{
    public class PackageStatusHistory : BaseEntity
    {
        public Guid PackageId { get; private set; }
        public PackageStatus Status { get; private set; }
        public string Reason { get; private set; } = string.Empty;
        public DateTime ChangedAt { get; private set; }

        private PackageStatusHistory() { }

        public static PackageStatusHistory Create(Guid packageId, PackageStatus status, string reason) =>
            new() { PackageId = packageId, Status = status, Reason = reason, ChangedAt = DateTime.UtcNow };
    }

}
