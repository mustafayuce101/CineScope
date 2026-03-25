import Foundation

final class MockMovieService: MovieServiceProtocol {
    private var allTitles: [Title] = []

    init() {
        loadMockData()
    }

    private func loadMockData() {
        guard let url = Bundle.main.url(forResource: "mock_titles", withExtension: "json"),
              let data = try? Data(contentsOf: url) else {
            return
        }
        let decoder = JSONDecoder()
        if let result = try? decoder.decode(SearchResult.self, from: data) {
            allTitles = result.titles
        }
    }

    private func simulateLatency() async {
        let delay = UInt64.random(in: 200_000_000...600_000_000)
        try? await Task.sleep(nanoseconds: delay)
    }

    func searchTitles(query: String, page: Int, pageSize: Int) async throws -> SearchResult {
        await simulateLatency()
        let filtered: [Title]
        if query.isEmpty {
            filtered = allTitles
        } else {
            let lowered = query.lowercased()
            filtered = allTitles.filter { title in
                title.title.lowercased().contains(lowered) ||
                (title.originalTitle?.lowercased().contains(lowered) ?? false) ||
                title.overview.lowercased().contains(lowered) ||
                title.cast.contains(where: { $0.name.lowercased().contains(lowered) }) ||
                title.directors.contains(where: { $0.lowercased().contains(lowered) }) ||
                title.genres.contains(where: { $0.name.lowercased().contains(lowered) })
            }
        }
        return paginate(filtered, page: page, pageSize: pageSize)
    }

    func getTitleDetail(id: String) async throws -> Title {
        await simulateLatency()
        guard let title = allTitles.first(where: { $0.contentItemId == id }) else {
            throw MovieServiceError.notFound
        }
        return title
    }

    func getTrailers(titleId: String) async throws -> [Trailer] {
        await simulateLatency()
        guard let title = allTitles.first(where: { $0.contentItemId == titleId }) else {
            throw MovieServiceError.notFound
        }
        return title.trailers
    }

    func getStreamingAvailability(titleId: String) async throws -> [StreamingAvailability] {
        await simulateLatency()
        guard let title = allTitles.first(where: { $0.contentItemId == titleId }) else {
            throw MovieServiceError.notFound
        }
        return title.streamingAvailability
    }

    func getGenres() async throws -> [Genre] {
        await simulateLatency()
        var seen = Set<String>()
        var genres: [Genre] = []
        for title in allTitles {
            for genre in title.genres {
                if seen.insert(genre.slug).inserted {
                    genres.append(genre)
                }
            }
        }
        return genres.sorted { $0.name < $1.name }
    }

    func discoverTitles(genreId: String?, type: TitleType?, page: Int, pageSize: Int) async throws -> SearchResult {
        await simulateLatency()
        var filtered = allTitles
        if let genreId {
            filtered = filtered.filter { $0.genres.contains(where: { $0.contentItemId == genreId }) }
        }
        if let type {
            filtered = filtered.filter { $0.contentType == type }
        }
        return paginate(filtered, page: page, pageSize: pageSize)
    }

    private func paginate(_ titles: [Title], page: Int, pageSize: Int) -> SearchResult {
        let start = (page - 1) * pageSize
        let end = min(start + pageSize, titles.count)
        let slice = start < titles.count ? Array(titles[start..<end]) : []
        return SearchResult(titles: slice, totalCount: titles.count, page: page, pageSize: pageSize)
    }
}
