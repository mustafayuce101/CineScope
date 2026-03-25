using Microsoft.Extensions.DependencyInjection;
using OrchardCore.CineScope.Models;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Handlers;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.Data;
using YesSql.Indexes;

namespace OrchardCore.CineScope.Indexes;

public class StreamingAvailabilityIndex : MapIndex
{
    public string ContentItemId { get; set; }
    public string ProviderContentItemId { get; set; }
    public bool Published { get; set; }
    public bool Latest { get; set; }
}

public class StreamingAvailabilityIndexProvider : ContentHandlerBase, IIndexProvider, IScopedIndexProvider
{
    private readonly IServiceProvider _serviceProvider;
    private readonly HashSet<string> _partRemoved = [];
    private IContentDefinitionManager _contentDefinitionManager;

    public StreamingAvailabilityIndexProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public override async Task UpdatedAsync(UpdateContentContext context)
    {
        var part = context.ContentItem.As<StreamingAvailabilityPart>();

        if (part != null)
        {
            _contentDefinitionManager ??= _serviceProvider.GetRequiredService<IContentDefinitionManager>();

            var contentTypeDefinition = await _contentDefinitionManager.GetTypeDefinitionAsync(context.ContentItem.ContentType);
            if (contentTypeDefinition?.Parts is not null && !contentTypeDefinition.Parts.Any(ctd => string.Equals(ctd.Name, nameof(StreamingAvailabilityPart), StringComparison.Ordinal)))
            {
                context.ContentItem.Remove<StreamingAvailabilityPart>();
                _partRemoved.Add(context.ContentItem.ContentItemId);
            }
        }
    }

    public string CollectionName { get; set; }

    public Type ForType() => typeof(ContentItem);

    public void Describe(IDescriptor context) => Describe((DescribeContext<ContentItem>)context);

    public void Describe(DescribeContext<ContentItem> context)
    {
        context.For<StreamingAvailabilityIndex>()
            .When(contentItem => contentItem.Has<StreamingAvailabilityPart>() || _partRemoved.Contains(contentItem.ContentItemId))
            .Map(contentItem =>
            {
                if (!contentItem.Published && !contentItem.Latest)
                {
                    return null;
                }

                var part = contentItem.As<StreamingAvailabilityPart>();
                if (part == null || part.Availability == null || part.Availability.Length == 0)
                {
                    return null;
                }

                return part.Availability.Select(a => new StreamingAvailabilityIndex
                {
                    ContentItemId = contentItem.ContentItemId,
                    ProviderContentItemId = a.ProviderContentItemId,
                    Published = contentItem.Published,
                    Latest = contentItem.Latest,
                });
            });
    }
}
