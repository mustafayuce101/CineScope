using System.Text.Json;
using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace OrchardCore.CineScope.Drivers;

public sealed class StreamingAvailabilityPartDisplayDriver : ContentPartDisplayDriver<StreamingAvailabilityPart>
{
    public override IDisplayResult Edit(StreamingAvailabilityPart part, BuildPartEditorContext context)
    {
        return Initialize<StreamingAvailabilityPartViewModel>("StreamingAvailabilityPart_Edit", model =>
        {
            model.AvailabilityJson = JsonSerializer.Serialize(part.Availability ?? []);
            model.StreamingAvailabilityPart = part;
        }).Location("Content:3");
    }

    public override async Task<IDisplayResult> UpdateAsync(StreamingAvailabilityPart part, UpdatePartEditorContext context)
    {
        var model = new StreamingAvailabilityPartViewModel();
        await context.Updater.TryUpdateModelAsync(model, Prefix);

        if (!string.IsNullOrWhiteSpace(model.AvailabilityJson))
            part.Availability = JsonSerializer.Deserialize<AvailabilityEntry[]>(model.AvailabilityJson) ?? [];

        return Edit(part, context);
    }
}
