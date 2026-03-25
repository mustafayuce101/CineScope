import Foundation

final class APIMovieService: MovieServiceProtocol {
    private let endpoints: APIEndpoints
    private let network: NetworkManager

    init(baseURL: String = "http://localhost:5000") {
        self.endpoints = APIEndpoints(baseURL: baseURL)
        self.network = NetworkManager()
    }

    func searchTitles(query: String, page: Int, pageSize: Int) async throws -> SearchResult {
        guard let url = endpoints.search(query: query, page: page, pageSize: pageSize) else {
            throw MovieServiceError.invalidURL
        }
        return try await network.fetch(url)
    }

    func getTitleDetail(id: String) async throws -> Title {
        guard let url = endpoints.titleDetail(id: id) else {
            throw MovieServiceError.invalidURL
        }
        return try await network.fetch(url)
    }

    func getTrailers(titleId: String) async throws -> [Trailer] {
        guard let url = endpoints.trailers(titleId: titleId) else {
            throw MovieServiceError.invalidURL
        }
        return try await network.fetch(url)
    }

    func getStreamingAvailability(titleId: String) async throws -> [StreamingAvailability] {
        guard let url = endpoints.availability(titleId: titleId) else {
            throw MovieServiceError.invalidURL
        }
        return try await network.fetch(url)
    }

    func getGenres() async throws -> [Genre] {
        guard let url = endpoints.genres() else {
            throw MovieServiceError.invalidURL
        }
        return try await network.fetch(url)
    }

    func discoverTitles(genreId: String?, type: TitleType?, page: Int, pageSize: Int) async throws -> SearchResult {
        guard let url = endpoints.search(query: "", type: type?.rawValue ?? "", page: page, pageSize: pageSize) else {
            throw MovieServiceError.invalidURL
        }
        return try await network.fetch(url)
    }
}
