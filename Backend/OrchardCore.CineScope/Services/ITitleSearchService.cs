using OrchardCore.ContentManagement;

namespace OrchardCore.CineScope.Services;

public interface ITitleSearchService
{
    Task<TitleSearchResult> SearchAsync(string query, string titleType, int page, int pageSize);
}

public class TitleSearchResult
{
    public List<ContentItem> Titles { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
