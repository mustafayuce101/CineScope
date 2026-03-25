using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using OrchardCore.CineScope.Services;

namespace OrchardCore.CineScope.Endpoints.Api;

public static class AvailabilityEndpoint
{
    public static IEndpointRouteBuilder AddCineScopeAvailabilityEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("api/cinescope/titles/{contentItemId}/availability", HandleAsync)
            .AllowAnonymous()
            .DisableAntiforgery();

        return builder;
    }

    private static async Task<IResult> HandleAsync(
        string contentItemId,
        IStreamingAvailabilityService availabilityService)
    {
        var availability = await availabilityService.GetAvailabilityAsync(contentItemId);

        var response = availability.Select(a => new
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
        });

        return Results.Ok(response);
    }
}
