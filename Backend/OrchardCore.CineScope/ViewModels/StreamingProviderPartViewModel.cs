using OrchardCore.CineScope.Models;

namespace OrchardCore.CineScope.ViewModels;

public class StreamingProviderPartViewModel
{
    public string Slug { get; set; }
    public string LogoUrl { get; set; }
    public string WebsiteUrl { get; set; }
    public StreamingProviderPart StreamingProviderPart { get; set; }
}
