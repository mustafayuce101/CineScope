using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Models;

public class MoviePart : ContentPart
{
    public string OriginalTitle { get; set; }
    public int ReleaseYear { get; set; }
    public int? Runtime { get; set; }
    public int? NumberOfSeasons { get; set; }
    public int? NumberOfEpisodes { get; set; }
    public double Rating { get; set; }
    public string Overview { get; set; }
    public string PosterUrl { get; set; }
    public string BackdropUrl { get; set; }
    public string TitleType { get; set; }
    public string[] Directors { get; set; } = [];
    public string[] Creators { get; set; } = [];
    public CastMemberEntry[] Cast { get; set; } = [];
    public GenreEntry[] Genres { get; set; } = [];
}

public class CastMemberEntry
{
    public string Name { get; set; }
    public string Character { get; set; }
    public string PhotoUrl { get; set; }
}

public class GenreEntry
{
    public string ContentItemId { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
}
