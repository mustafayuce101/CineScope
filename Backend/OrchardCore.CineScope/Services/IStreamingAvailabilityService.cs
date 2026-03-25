namespace OrchardCore.CineScope.Services;

public interface IStreamingAvailabilityService
{
    Task<List<EnrichedAvailabilityEntry>> GetAvailabilityAsync(string contentItemId);
}

public class EnrichedAvailabilityEntry
{
    public ProviderInfo Provider { get; set; }
    public string WatchUrl { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }
}

public class ProviderInfo
{
    public string ContentItemId { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string LogoUrl { get; set; }
}
