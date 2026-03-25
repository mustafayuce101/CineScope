import Foundation

struct CastMember: Codable, Identifiable, Hashable {
    let name: String
    let character: String
    let photoUrl: String?

    var id: String { "\(name)-\(character)" }
}
