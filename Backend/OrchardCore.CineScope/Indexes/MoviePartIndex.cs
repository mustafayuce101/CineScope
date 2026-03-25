using Microsoft.Extensions.DependencyInjection;
using OrchardCore.CineScope.Models;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Handlers;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.Data;
using YesSql.Indexes;

namespace OrchardCore.CineScope.Indexes;

public class MoviePartIndex : MapIndex
{
    public string ContentItemId { get; set; }
    public string TitleType { get; set; }
    public string OriginalTitle { get; set; }
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public bool Published { get; set; }
    public bool Latest { get; set; }
}

public class MoviePartIndexProvider : ContentHandlerBase, IIndexProvider, IScopedIndexProvider
{
    private readonly IServiceProvider _serviceProvider;
    private readonly HashSet<string> _partRemoved = [];
    private IContentDefinitionManager _contentDefinitionManager;

    public MoviePartIndexProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public override async Task UpdatedAsync(UpdateContentContext context)
    {
        var part = context.ContentItem.As<MoviePart>();

        if (part != null)
        {
            _contentDefinitionManager ??= _serviceProvider.GetRequiredService<IContentDefinitionManager>();

            var contentTypeDefinition = await _contentDefinitionManager.GetTypeDefinitionAsync(context.ContentItem.ContentType);
            if (contentTypeDefinition?.Parts is not null && !contentTypeDefinition.Parts.Any(ctd => string.Equals(ctd.Name, nameof(MoviePart), StringComparison.Ordinal)))
            {
                context.ContentItem.Remove<MoviePart>();
                _partRemoved.Add(context.ContentItem.ContentItemId);
            }
        }
    }

    public string CollectionName { get; set; }

    public Type ForType() => typeof(ContentItem);

    public void Describe(IDescriptor context) => Describe((DescribeContext<ContentItem>)context);

    public void Describe(DescribeContext<ContentItem> context)
    {
        context.For<MoviePartIndex>()
            .When(contentItem => contentItem.Has<MoviePart>() || _partRemoved.Contains(contentItem.ContentItemId))
            .Map(contentItem =>
            {
                if (!contentItem.Published && !contentItem.Latest)
                {
                    return null;
                }

                var part = contentItem.As<MoviePart>();
                if (part == null)
                {
                    return null;
                }

                return new MoviePartIndex
                {
                    ContentItemId = contentItem.ContentItemId,
                    TitleType = part.TitleType ?? contentItem.ContentType,
                    OriginalTitle = part.OriginalTitle?.ToLowerInvariant(),
                    ReleaseYear = part.ReleaseYear,
                    Rating = part.Rating,
                    Published = contentItem.Published,
                    Latest = contentItem.Latest,
                };
            });
    }
}
