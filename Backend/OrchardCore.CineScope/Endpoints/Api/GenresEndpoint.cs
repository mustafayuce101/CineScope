using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using OrchardCore.CineScope.Indexes;
using OrchardCore.CineScope.Models;
using OrchardCore.ContentManagement;
using YesSql;

namespace OrchardCore.CineScope.Endpoints.Api;

public static class GenresEndpoint
{
    public static IEndpointRouteBuilder AddCineScopeGenresEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("api/cinescope/genres", HandleAsync)
            .AllowAnonymous()
            .DisableAntiforgery();

        return builder;
    }

    private static async Task<IResult> HandleAsync(YesSql.ISession session)
    {
        var titles = await session.Query<ContentItem, MoviePartIndex>(x => x.Published && x.Latest)
            .ListAsync();

        var genres = titles
            .Select(t => t.As<MoviePart>())
            .Where(p => p?.Genres != null)
            .SelectMany(p => p.Genres)
            .GroupBy(g => g.Slug)
            .Select(g => g.First())
            .OrderBy(g => g.Name)
            .Select(g => new
            {
                contentItemId = g.ContentItemId,
                name = g.Name,
                slug = g.Slug,
            });

        return Results.Ok(genres);
    }
}
