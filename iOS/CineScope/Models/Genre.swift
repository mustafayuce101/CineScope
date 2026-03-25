import Foundation

struct Genre: Codable, Identifiable, Hashable {
    let contentItemId: String
    let name: String
    let slug: String

    var id: String { contentItemId }
}
