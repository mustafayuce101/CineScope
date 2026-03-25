import Foundation

struct SearchResult: Codable {
    let titles: [Title]
    let totalCount: Int
    let page: Int
    let pageSize: Int

    var hasMore: Bool {
        page * pageSize < totalCount
    }
}
