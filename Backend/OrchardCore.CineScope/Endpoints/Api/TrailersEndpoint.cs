using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using OrchardCore.CineScope.Models;
using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Endpoints.Api;

public static class TrailersEndpoint
{
    public static IEndpointRouteBuilder AddCineScopeTrailersEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("api/cinescope/titles/{contentItemId}/trailers", HandleAsync)
            .AllowAnonymous()
            .DisableAntiforgery();

        return builder;
    }

    private static async Task<IResult> HandleAsync(
        string contentItemId,
        IContentManager contentManager)
    {
        var contentItem = await contentManager.GetAsync(contentItemId);
        if (contentItem == null)
        {
            return TypedResults.NotFound();
        }

        var part = contentItem.As<TrailerPart>();
        var trailers = part?.Trailers ?? [];

        var response = trailers.Select(t => new
        {
            title = t.Title,
            url = t.Url,
            thumbnailUrl = t.ThumbnailUrl,
            type = t.Type,
        });

        return Results.Ok(response);
    }
}
