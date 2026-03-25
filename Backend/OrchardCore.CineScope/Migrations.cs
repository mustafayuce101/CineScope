using OrchardCore.CineScope.Indexes;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.ContentManagement.Metadata.Settings;
using OrchardCore.Data.Migration;
using OrchardCore.Recipes.Services;
using YesSql.Sql;

namespace OrchardCore.CineScope;

public sealed class Migrations : DataMigration
{
    private readonly IContentDefinitionManager _contentDefinitionManager;
    private readonly IRecipeMigrator _recipeMigrator;

    public Migrations(
        IContentDefinitionManager contentDefinitionManager,
        IRecipeMigrator recipeMigrator)
    {
        _contentDefinitionManager = contentDefinitionManager;
        _recipeMigrator = recipeMigrator;
    }

    public async Task<int> CreateAsync()
    {
        // Define content parts
        await _contentDefinitionManager.AlterPartDefinitionAsync("MoviePart", part => part
            .Attachable()
            .WithDescription("Movie or TV series metadata including year, runtime, rating, cast, and genres.")
        );

        await _contentDefinitionManager.AlterPartDefinitionAsync("TrailerPart", part => part
            .Attachable()
            .WithDescription("Trailers for a movie or TV series.")
        );

        await _contentDefinitionManager.AlterPartDefinitionAsync("StreamingAvailabilityPart", part => part
            .Attachable()
            .WithDescription("Streaming platform availability for a title.")
        );

        await _contentDefinitionManager.AlterPartDefinitionAsync("StreamingProviderPart", part => part
            .Attachable()
            .WithDescription("Streaming provider identity (Netflix, Disney+, etc.).")
        );

        // Content Type: Movie
        await _contentDefinitionManager.AlterTypeDefinitionAsync("Movie", type => type
            .Creatable()
            .Listable()
            .Draftable()
            .Versionable()
            .WithPart("TitlePart", part => part.WithPosition("0"))
            .WithPart("MoviePart", part => part.WithPosition("1"))
            .WithPart("TrailerPart", part => part.WithPosition("2"))
            .WithPart("StreamingAvailabilityPart", part => part.WithPosition("3"))
        );

        // Content Type: Series
        await _contentDefinitionManager.AlterTypeDefinitionAsync("Series", type => type
            .Creatable()
            .Listable()
            .Draftable()
            .Versionable()
            .WithPart("TitlePart", part => part.WithPosition("0"))
            .WithPart("MoviePart", part => part.WithPosition("1"))
            .WithPart("TrailerPart", part => part.WithPosition("2"))
            .WithPart("StreamingAvailabilityPart", part => part.WithPosition("3"))
        );

        // Content Type: StreamingProvider
        await _contentDefinitionManager.AlterTypeDefinitionAsync("StreamingProvider", type => type
            .Creatable()
            .Listable()
            .Draftable()
            .Versionable()
            .WithPart("TitlePart", part => part.WithPosition("0"))
            .WithPart("StreamingProviderPart", part => part.WithPosition("1"))
        );

        // Create MoviePartIndex table
        await SchemaBuilder.CreateMapIndexTableAsync<MoviePartIndex>(table => table
            .Column<string>("ContentItemId", c => c.WithLength(26))
            .Column<string>("TitleType", c => c.WithLength(20))
            .Column<string>("OriginalTitle", c => c.WithLength(500))
            .Column<int>("ReleaseYear")
            .Column<double>("Rating")
            .Column<bool>("Published")
            .Column<bool>("Latest")
        );

        await SchemaBuilder.AlterIndexTableAsync<MoviePartIndex>(table => table
            .CreateIndex("IDX_MoviePartIndex_DocumentId",
                "DocumentId",
                "ContentItemId",
                "TitleType",
                "Published",
                "Latest")
        );

        // Create StreamingAvailabilityIndex table
        await SchemaBuilder.CreateMapIndexTableAsync<StreamingAvailabilityIndex>(table => table
            .Column<string>("ContentItemId", c => c.WithLength(26))
            .Column<string>("ProviderContentItemId", c => c.WithLength(26))
            .Column<bool>("Published")
            .Column<bool>("Latest")
        );

        await SchemaBuilder.AlterIndexTableAsync<StreamingAvailabilityIndex>(table => table
            .CreateIndex("IDX_StreamingAvailabilityIndex_DocumentId",
                "DocumentId",
                "ContentItemId",
                "ProviderContentItemId",
                "Published",
                "Latest")
        );

        // Seed data
        await _recipeMigrator.ExecuteAsync("cinescope-seed.recipe.json", this);

        return 1;
    }
}
