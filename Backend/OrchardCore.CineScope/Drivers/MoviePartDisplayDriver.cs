using System.Text.Json;
using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace OrchardCore.CineScope.Drivers;

public sealed class MoviePartDisplayDriver : ContentPartDisplayDriver<MoviePart>
{
    public override IDisplayResult Edit(MoviePart part, BuildPartEditorContext context)
    {
        return Initialize<MoviePartViewModel>("MoviePart_Edit", model =>
        {
            model.OriginalTitle = part.OriginalTitle;
            model.ReleaseYear = part.ReleaseYear;
            model.Runtime = part.Runtime;
            model.NumberOfSeasons = part.NumberOfSeasons;
            model.NumberOfEpisodes = part.NumberOfEpisodes;
            model.Rating = part.Rating;
            model.Overview = part.Overview;
            model.PosterUrl = part.PosterUrl;
            model.BackdropUrl = part.BackdropUrl;
            model.TitleType = part.TitleType;
            model.DirectorsJson = JsonSerializer.Serialize(part.Directors ?? []);
            model.CreatorsJson = JsonSerializer.Serialize(part.Creators ?? []);
            model.CastJson = JsonSerializer.Serialize(part.Cast ?? []);
            model.GenresJson = JsonSerializer.Serialize(part.Genres ?? []);
            model.MoviePart = part;
        }).Location("Content:1");
    }

    public override async Task<IDisplayResult> UpdateAsync(MoviePart part, UpdatePartEditorContext context)
    {
        var model = new MoviePartViewModel();
        await context.Updater.TryUpdateModelAsync(model, Prefix);

        part.OriginalTitle = model.OriginalTitle;
        part.ReleaseYear = model.ReleaseYear;
        part.Runtime = model.Runtime;
        part.NumberOfSeasons = model.NumberOfSeasons;
        part.NumberOfEpisodes = model.NumberOfEpisodes;
        part.Rating = model.Rating;
        part.Overview = model.Overview;
        part.PosterUrl = model.PosterUrl;
        part.BackdropUrl = model.BackdropUrl;
        part.TitleType = model.TitleType;

        if (!string.IsNullOrWhiteSpace(model.DirectorsJson))
            part.Directors = JsonSerializer.Deserialize<string[]>(model.DirectorsJson) ?? [];

        if (!string.IsNullOrWhiteSpace(model.CreatorsJson))
            part.Creators = JsonSerializer.Deserialize<string[]>(model.CreatorsJson) ?? [];

        if (!string.IsNullOrWhiteSpace(model.CastJson))
            part.Cast = JsonSerializer.Deserialize<CastMemberEntry[]>(model.CastJson) ?? [];

        if (!string.IsNullOrWhiteSpace(model.GenresJson))
            part.Genres = JsonSerializer.Deserialize<GenreEntry[]>(model.GenresJson) ?? [];

        return Edit(part, context);
    }
}
