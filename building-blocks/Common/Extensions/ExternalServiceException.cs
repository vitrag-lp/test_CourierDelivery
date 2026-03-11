using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Exceptions
{
    public class ExternalServiceException : Exception
    {
        public string ServiceName { get; }
        public ExternalServiceException(string service, string message)
            : base($"[{service}] {message}") { ServiceName = service; }
        public ExternalServiceException(string service, string message, Exception inner)
            : base($"[{service}] {message}", inner) { ServiceName = service; }
    }
}
