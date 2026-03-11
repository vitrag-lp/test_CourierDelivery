using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class DuplicateRegistrationException : Exception
    {
        public DuplicateRegistrationException(string reg)
            : base($"A vehicle with registration number '{reg}' already exists.") { }
    }

}
