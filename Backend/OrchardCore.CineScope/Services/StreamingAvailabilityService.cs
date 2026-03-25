using OrchardCore.CineScope.Models;
using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Services;

public sealed class StreamingAvailabilityService : IStreamingAvailabilityService
{
    private readonly IContentManager _contentManager;

    public StreamingAvailabilityService(IContentManager contentManager)
    {
        _contentManager = contentManager;
    }

    public async Task<List<EnrichedAvailabilityEntry>> GetAvailabilityAsync(string contentItemId)
    {
        var contentItem = await _contentManager.GetAsync(contentItemId);
        if (contentItem == null)
        {
            return [];
        }

        var part = contentItem.As<StreamingAvailabilityPart>();
        if (part?.Availability == null || part.Availability.Length == 0)
        {
            return [];
        }

        var result = new List<EnrichedAvailabilityEntry>();

        foreach (var entry in part.Availability)
        {
            var providerItem = await _contentManager.GetAsync(entry.ProviderContentItemId);
            var providerPart = providerItem?.As<StreamingProviderPart>();

            result.Add(new EnrichedAvailabilityEntry
            {
                Provider = new ProviderInfo
                {
                    ContentItemId = entry.ProviderContentItemId,
                    Name = providerItem?.DisplayText ?? "Unknown",
                    Slug = providerPart?.Slug ?? "",
                    LogoUrl = providerPart?.LogoUrl ?? "",
                },
                WatchUrl = entry.WatchUrl,
                AvailableFrom = entry.AvailableFrom,
                AvailableUntil = entry.AvailableUntil,
            });
        }

        return result;
    }
}
