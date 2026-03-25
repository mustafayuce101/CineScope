import Foundation

protocol MovieServiceProtocol {
    func searchTitles(query: String, page: Int, pageSize: Int) async throws -> SearchResult
    func getTitleDetail(id: String) async throws -> Title
    func getTrailers(titleId: String) async throws -> [Trailer]
    func getStreamingAvailability(titleId: String) async throws -> [StreamingAvailability]
    func getGenres() async throws -> [Genre]
    func discoverTitles(genreId: String?, type: TitleType?, page: Int, pageSize: Int) async throws -> SearchResult
}

enum MovieServiceError: LocalizedError {
    case notFound
    case networkError(Error)
    case decodingError(Error)
    case invalidURL

    var errorDescription: String? {
        switch self {
        case .notFound:
            return "The requested title was not found."
        case .networkError(let error):
            return "Network error: \(error.localizedDescription)"
        case .decodingError(let error):
            return "Failed to process data: \(error.localizedDescription)"
        case .invalidURL:
            return "Invalid URL."
        }
    }
}
