using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Models;

public class TrailerPart : ContentPart
{
    public TrailerEntry[] Trailers { get; set; } = [];
}

public class TrailerEntry
{
    public string Title { get; set; }
    public string Url { get; set; }
    public string ThumbnailUrl { get; set; }
    public string Type { get; set; }
}
