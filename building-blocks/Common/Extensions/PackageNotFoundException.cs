namespace Common.Exceptions
{
    public class PackageNotFoundException : Exception
    {
        public PackageNotFoundException(Guid id) : base($"Package with ID '{id}' was not found.") { }
        public PackageNotFoundException(string trackingNumber) : base($"Package with tracking number '{trackingNumber}' was not found.") { }
    }
}
