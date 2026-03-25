import Foundation

struct APIEndpoints {
    let baseURL: String

    init(baseURL: String = "http://localhost:5000") {
        self.baseURL = baseURL
    }

    func search(query: String = "", type: String = "", page: Int = 1, pageSize: Int = 20) -> URL? {
        var components = URLComponents(string: "\(baseURL)/api/cinescope/search")
        var items: [URLQueryItem] = []

        if !query.isEmpty { items.append(URLQueryItem(name: "query", value: query)) }
        if !type.isEmpty { items.append(URLQueryItem(name: "type", value: type)) }
        items.append(URLQueryItem(name: "page", value: String(page)))
        items.append(URLQueryItem(name: "pageSize", value: String(pageSize)))

        components?.queryItems = items
        return components?.url
    }

    func titleDetail(id: String) -> URL? {
        URL(string: "\(baseURL)/api/cinescope/titles/\(id)")
    }

    func trailers(titleId: String) -> URL? {
        URL(string: "\(baseURL)/api/cinescope/titles/\(titleId)/trailers")
    }

    func availability(titleId: String) -> URL? {
        URL(string: "\(baseURL)/api/cinescope/titles/\(titleId)/availability")
    }

    func genres() -> URL? {
        URL(string: "\(baseURL)/api/cinescope/genres")
    }
}
