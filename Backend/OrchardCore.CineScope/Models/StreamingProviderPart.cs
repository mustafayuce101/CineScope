using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Models;

public class StreamingProviderPart : ContentPart
{
    public string Slug { get; set; }
    public string LogoUrl { get; set; }
    public string WebsiteUrl { get; set; }
}
