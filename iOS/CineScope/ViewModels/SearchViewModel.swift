import Foundation
import Combine

@MainActor
final class SearchViewModel: ObservableObject {
    @Published var searchQuery = ""
    @Published var results: [Title] = []
    @Published var isLoading = false
    @Published var errorMessage: String?
    @Published var hasSearched = false
    @Published var popularTitles: [Title] = []
    @Published var isLoadingPopular = false
    @Published var genres: [Genre] = []
    @Published var selectedGenre: Genre?

    private let service: MovieServiceProtocol
    private var currentPage = 1
    private var totalCount = 0
    private var cancellables = Set<AnyCancellable>()
    private var searchTask: Task<Void, Never>?
    private let pageSize = 20

    var hasMoreResults: Bool {
        currentPage * pageSize < totalCount
    }

    init(service: MovieServiceProtocol) {
        self.service = service
        setupDebounce()
        Task {
            await loadGenres()
            await loadPopularTitles()
        }
    }

    private func loadGenres() async {
        do {
            genres = try await service.getGenres()
        } catch {
            // Silent fail
        }
    }

    private func loadPopularTitles() async {
        isLoadingPopular = true
        do {
            let result = try await service.discoverTitles(genreId: selectedGenre?.contentItemId, type: nil, page: 1, pageSize: 10)
            popularTitles = result.titles
        } catch {
            // Silent fail — popular titles are non-critical
        }
        isLoadingPopular = false
    }

    func selectGenre(_ genre: Genre?) {
        selectedGenre = (selectedGenre?.contentItemId == genre?.contentItemId) ? nil : genre
        Task { await loadPopularTitles() }
    }

    private func setupDebounce() {
        $searchQuery
            .debounce(for: .milliseconds(300), scheduler: RunLoop.main)
            .removeDuplicates()
            .sink { [weak self] query in
                guard let self else { return }
                self.searchTask?.cancel()
                self.searchTask = Task { await self.performSearch(query: query) }
            }
            .store(in: &cancellables)
    }

    private func performSearch(query: String) async {
        currentPage = 1
        results = []
        hasSearched = !query.isEmpty

        guard !query.isEmpty else {
            totalCount = 0
            return
        }

        isLoading = true
        errorMessage = nil

        do {
            let result = try await service.searchTitles(query: query, page: 1, pageSize: pageSize)
            guard !Task.isCancelled else { return }
            results = result.titles
            totalCount = result.totalCount
            currentPage = 1
        } catch {
            guard !Task.isCancelled else { return }
            errorMessage = error.localizedDescription
        }

        isLoading = false
    }

    func loadMore() async {
        guard hasMoreResults, !isLoading else { return }

        isLoading = true
        let nextPage = currentPage + 1

        do {
            let result = try await service.searchTitles(query: searchQuery, page: nextPage, pageSize: pageSize)
            results.append(contentsOf: result.titles)
            totalCount = result.totalCount
            currentPage = nextPage
        } catch {
            errorMessage = error.localizedDescription
        }

        isLoading = false
    }
}
