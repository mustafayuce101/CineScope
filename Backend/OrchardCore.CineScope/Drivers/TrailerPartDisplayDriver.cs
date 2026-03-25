using System.Text.Json;
using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace OrchardCore.CineScope.Drivers;

public sealed class TrailerPartDisplayDriver : ContentPartDisplayDriver<TrailerPart>
{
    public override IDisplayResult Edit(TrailerPart part, BuildPartEditorContext context)
    {
        return Initialize<TrailerPartViewModel>("TrailerPart_Edit", model =>
        {
            model.TrailersJson = JsonSerializer.Serialize(part.Trailers ?? []);
            model.TrailerPart = part;
        }).Location("Content:2");
    }

    public override async Task<IDisplayResult> UpdateAsync(TrailerPart part, UpdatePartEditorContext context)
    {
        var model = new TrailerPartViewModel();
        await context.Updater.TryUpdateModelAsync(model, Prefix);

        if (!string.IsNullOrWhiteSpace(model.TrailersJson))
            part.Trailers = JsonSerializer.Deserialize<TrailerEntry[]>(model.TrailersJson) ?? [];

        return Edit(part, context);
    }
}
