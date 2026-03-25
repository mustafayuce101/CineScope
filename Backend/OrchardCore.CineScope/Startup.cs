using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.Data;
using OrchardCore.Data.Migration;
using OrchardCore.Environment.Shell.Configuration;
using OrchardCore.Modules;
using OrchardCore.CineScope.Drivers;
using OrchardCore.CineScope.Endpoints.Api;
using OrchardCore.CineScope.Indexes;
using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.Services;
using OrchardCore.CineScope.Services.Storage;

namespace OrchardCore.CineScope;

public sealed class Startup : StartupBase
{
    private readonly IShellConfiguration _configuration;
    private readonly ILogger<Startup> _logger;

    public Startup(IShellConfiguration configuration, ILogger<Startup> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public override void ConfigureServices(IServiceCollection services)
    {
        // Content Parts
        services.AddContentPart<MoviePart>()
            .UseDisplayDriver<MoviePartDisplayDriver>();

        services.AddContentPart<TrailerPart>()
            .UseDisplayDriver<TrailerPartDisplayDriver>();

        services.AddContentPart<StreamingProviderPart>()
            .UseDisplayDriver<StreamingProviderPartDisplayDriver>();

        services.AddContentPart<StreamingAvailabilityPart>()
            .UseDisplayDriver<StreamingAvailabilityPartDisplayDriver>();

        // Index Providers
        services.AddIndexProvider<MoviePartIndexProvider>();
        services.AddIndexProvider<StreamingAvailabilityIndexProvider>();

        // Services
        services.AddScoped<ITitleSearchService, TitleSearchService>();
        services.AddScoped<IStreamingAvailabilityService, StreamingAvailabilityService>();

        // Media Storage Provider - S3 if configured, local otherwise
        var s3Options = new CineScopeS3Options();
        _configuration.GetSection("OrchardCore_CineScope_S3").Bind(s3Options);

        if (s3Options.IsValid())
        {
            _logger.LogInformation(
                "CineScope using S3 media storage. Bucket: {BucketName}, Region: {Region}",
                s3Options.BucketName, s3Options.Region);

            services.Configure<CineScopeS3Options>(
                _configuration.GetSection("OrchardCore_CineScope_S3"));
            services.AddScoped<IMediaStorageProvider, S3MediaStorageProvider>();
        }
        else
        {
            _logger.LogInformation("CineScope using local media storage (S3 not configured).");
            services.AddScoped<IMediaStorageProvider, LocalMediaStorageProvider>();
        }

        // Migrations
        services.AddDataMigration<Migrations>();
    }

    public override void Configure(IApplicationBuilder builder, IEndpointRouteBuilder routes, IServiceProvider serviceProvider)
    {
        routes.AddCineScopeSearchEndpoint()
            .AddCineScopeTitleDetailEndpoint()
            .AddCineScopeTrailersEndpoint()
            .AddCineScopeAvailabilityEndpoint()
            .AddCineScopeGenresEndpoint();
    }
}
