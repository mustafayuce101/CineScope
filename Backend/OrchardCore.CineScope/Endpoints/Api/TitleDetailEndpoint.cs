using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.Services;
using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Endpoints.Api;

public static class TitleDetailEndpoint
{
    public static IEndpointRouteBuilder AddCineScopeTitleDetailEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("api/cinescope/titles/{contentItemId}", HandleAsync)
            .AllowAnonymous()
            .DisableAntiforgery();

        return builder;
    }

    private static async Task<IResult> HandleAsync(
        string contentItemId,
        IContentManager contentManager,
        IStreamingAvailabilityService availabilityService)
    {
        var contentItem = await contentManager.GetAsync(contentItemId);
        if (contentItem == null)
        {
            return TypedResults.NotFound();
        }

        var moviePart = contentItem.As<MoviePart>();
        if (moviePart == null)
        {
            return TypedResults.NotFound();
        }

        var enrichedAvailability = await availabilityService.GetAvailabilityAsync(contentItemId);

        var response = new
        {
            contentItemId = contentItem.ContentItemId,
            contentType = contentItem.ContentType,
            displayText = contentItem.DisplayText,
            moviePart = new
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
            },
            trailerPart = SearchEndpoint.FormatTrailerPart(contentItem),
            streamingAvailabilityPart = enrichedAvailability.Count > 0 ? new
            {
                availability = enrichedAvailability.Select(a => new
                {
                    provider = new
                    {
                        contentItemId = a.Provider.ContentItemId,
                        name = a.Provider.Name,
                        slug = a.Provider.Slug,
                        logoUrl = a.Provider.LogoUrl,
                    },
                    watchUrl = a.WatchUrl,
                    availableFrom = a.AvailableFrom,
                    availableUntil = a.AvailableUntil,
                }),
            } : null,
        };

        return Results.Ok(response);
    }
}
