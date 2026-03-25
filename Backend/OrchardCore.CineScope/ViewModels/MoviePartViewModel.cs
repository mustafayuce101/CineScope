using OrchardCore.CineScope.Models;

namespace OrchardCore.CineScope.ViewModels;

public class MoviePartViewModel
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
    public string DirectorsJson { get; set; }
    public string CreatorsJson { get; set; }
    public string CastJson { get; set; }
    public string GenresJson { get; set; }
    public MoviePart MoviePart { get; set; }
}
