using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Models;

public class StreamingAvailabilityPart : ContentPart
{
    public AvailabilityEntry[] Availability { get; set; } = [];
}

public class AvailabilityEntry
{
    public string ProviderContentItemId { get; set; }
    public string WatchUrl { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }
}
