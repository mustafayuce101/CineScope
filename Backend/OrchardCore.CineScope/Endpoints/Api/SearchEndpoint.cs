using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.Services;
using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Endpoints.Api;

public static class SearchEndpoint
{
    public static IEndpointRouteBuilder AddCineScopeSearchEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("api/cinescope/search", HandleAsync)
            .AllowAnonymous()
            .DisableAntiforgery();

        return builder;
    }

    private static async Task<IResult> HandleAsync(
        string query = "",
        string type = "",
        int page = 1,
        int pageSize = 20,
        ITitleSearchService searchService = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 20;

        var result = await searchService.SearchAsync(query, type, page, pageSize);

        var response = new
        {
            titles = result.Titles.Select(item =>
            {
                var moviePart = item.As<MoviePart>();
                return new
                {
                    contentItemId = item.ContentItemId,
                    contentType = item.ContentType,
                    displayText = item.DisplayText,
                    moviePart = moviePart != null ? new
                    {
                        originalTitle = moviePart.OriginalTitle,
                        releaseYear = moviePart.ReleaseYear,
                        runtime = moviePart.Runtime,
                        numberOfSeasons = moviePart.NumberOfSeasons,
                        numberOfEpisodes = moviePart.NumberOfEpisodes,
                        rating = moviePart.Rating,
                        overview = moviePart.Overview,
                        posterUrl = moviePart.PosterUrl,
                        backdropUrl = moviePart.BackdropUrl,
                        directors = moviePart.Directors,
                        creators = moviePart.Creators,
                        cast = moviePart.Cast?.Select(c => new { name = c.Name, character = c.Character, photoUrl = c.PhotoUrl }),
                        genres = moviePart.Genres?.Select(g => new { contentItemId = g.ContentItemId, name = g.Name, slug = g.Slug }),
                    } : null,
                    trailerPart = FormatTrailerPart(item),
                    streamingAvailabilityPart = FormatAvailabilityPart(item),
                };
            }),
            totalCount = result.TotalCount,
            page = result.Page,
            pageSize = result.PageSize,
        };

        return Results.Ok(response);
    }

    internal static object FormatTrailerPart(ContentItem item)
    {
        var part = item.As<Models.TrailerPart>();
        if (part?.Trailers == null || part.Trailers.Length == 0) return null;

        return new
        {
            trailers = part.Trailers.Select(t => new
            {
                title = t.Title,
                url = t.Url,
                thumbnailUrl = t.ThumbnailUrl,
                type = t.Type,
            }),
        };
    }

    internal static object FormatAvailabilityPart(ContentItem item)
    {
        var part = item.As<Models.StreamingAvailabilityPart>();
        if (part?.Availability == null || part.Availability.Length == 0) return null;

        return new
        {
            availability = part.Availability.Select(a => new
            {
                providerContentItemId = a.ProviderContentItemId,
                watchUrl = a.WatchUrl,
                availableFrom = a.AvailableFrom,
                availableUntil = a.AvailableUntil,
            }),
        };
    }
}
