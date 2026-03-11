namespace ApiGateway.Configuration
{
    public sealed class ServiceUrlsSettings
    {
        public const string SectionName = "ServiceUrls";

        public string PackageService { get; init; } = string.Empty;
        public string OfferService { get; init; } = string.Empty;
        public string DeliveryService { get; init; } = string.Empty;
        public string VehicleService { get; init; } = string.Empty;
    }
}
