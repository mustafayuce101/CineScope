using OrchardCore.CineScope.Indexes;
using OrchardCore.CineScope.Models;
using OrchardCore.ContentManagement;
using YesSql;

namespace OrchardCore.CineScope.Services;

public sealed class TitleSearchService : ITitleSearchService
{
    private readonly ISession _session;

    public TitleSearchService(ISession session)
    {
        _session = session;
    }

    public async Task<TitleSearchResult> SearchAsync(string query, string titleType, int page, int pageSize)
    {
        var baseQuery = _session.Query<ContentItem, MoviePartIndex>(x => x.Published && x.Latest);

        if (!string.IsNullOrWhiteSpace(titleType))
        {
            baseQuery = baseQuery.With<MoviePartIndex>(x => x.TitleType == titleType);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var lowerQuery = query.ToLowerInvariant();
            baseQuery = baseQuery.With<MoviePartIndex>(x => x.OriginalTitle.Contains(lowerQuery));
        }

        var totalCount = await baseQuery.CountAsync();

        var skip = (page - 1) * pageSize;
        var titles = await baseQuery
            .OrderByDescending(x => x.Rating)
            .Skip(skip)
            .Take(pageSize)
            .ListAsync();

        return new TitleSearchResult
        {
            Titles = titles.ToList(),
            TotalCount = (int)totalCount,
            Page = page,
            PageSize = pageSize,
        };
    }
}
