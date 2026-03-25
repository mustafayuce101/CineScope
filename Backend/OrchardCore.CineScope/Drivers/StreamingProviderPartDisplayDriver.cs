using OrchardCore.CineScope.Models;
using OrchardCore.CineScope.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace OrchardCore.CineScope.Drivers;

public sealed class StreamingProviderPartDisplayDriver : ContentPartDisplayDriver<StreamingProviderPart>
{
    public override IDisplayResult Edit(StreamingProviderPart part, BuildPartEditorContext context)
    {
        return Initialize<StreamingProviderPartViewModel>("StreamingProviderPart_Edit", model =>
        {
            model.Slug = part.Slug;
            model.LogoUrl = part.LogoUrl;
            model.WebsiteUrl = part.WebsiteUrl;
            model.StreamingProviderPart = part;
        }).Location("Content:1");
    }

    public override async Task<IDisplayResult> UpdateAsync(StreamingProviderPart part, UpdatePartEditorContext context)
    {
        var model = new StreamingProviderPartViewModel();
        await context.Updater.TryUpdateModelAsync(model, Prefix);

        part.Slug = model.Slug;
        part.LogoUrl = model.LogoUrl;
        part.WebsiteUrl = model.WebsiteUrl;

        return Edit(part, context);
    }
}
