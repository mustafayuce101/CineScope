import Foundation

final class NetworkManager {
    private let session: URLSession
    private let decoder: JSONDecoder

    init(session: URLSession = .shared) {
        self.session = session
        self.decoder = JSONDecoder()
    }

    func fetch<T: Decodable>(_ url: URL) async throws -> T {
        let (data, response) = try await session.data(from: url)

        guard let httpResponse = response as? HTTPURLResponse else {
            throw MovieServiceError.networkError(URLError(.badServerResponse))
        }

        guard (200...299).contains(httpResponse.statusCode) else {
            if httpResponse.statusCode == 404 {
                throw MovieServiceError.notFound
            }
            throw MovieServiceError.networkError(URLError(.badServerResponse))
        }

        do {
            return try decoder.decode(T.self, from: data)
        } catch {
            throw MovieServiceError.decodingError(error)
        }
    }
}
