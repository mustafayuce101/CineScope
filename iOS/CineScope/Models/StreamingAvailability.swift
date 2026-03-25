import Foundation

struct StreamingAvailability: Codable, Identifiable, Hashable {
    let provider: StreamingProvider
    let watchUrl: String?
    let availableFrom: String?
    let availableUntil: String?

    var id: String { provider.id }
}
