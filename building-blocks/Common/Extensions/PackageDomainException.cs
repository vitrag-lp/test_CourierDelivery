using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Exceptions
{
    public class PackageDomainException : Exception
    {
        public PackageDomainException(string message) : base(message) { }
        public PackageDomainException(string message, Exception inner) : base(message, inner) { }
    }
}
