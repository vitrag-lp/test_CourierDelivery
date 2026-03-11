using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class VehicleNotFoundException : Exception
    {
        public VehicleNotFoundException(Guid id) : base($"Vehicle '{id}' was not found.") { }
        public VehicleNotFoundException(string reg) : base($"Vehicle with registration '{reg}' was not found.") { }
    }
}
