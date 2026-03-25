import Foundation
import SwiftUI

struct StreamingProvider: Codable, Identifiable, Hashable {
    let contentItemId: String
    let name: String
    let slug: String
    let logoUrl: String

    var id: String { contentItemId }

    var brandColor: Color {
        switch slug {
        case "netflix": return Color(red: 0.89, green: 0.07, blue: 0.13)
        case "disneyplus": return Color(red: 0.04, green: 0.10, blue: 0.40)
        case "amazon-prime-video": return Color(red: 0.0, green: 0.66, blue: 0.93)
        case "apple-tv-plus": return Color(red: 0.0, green: 0.0, blue: 0.0)
        case "blutv": return Color(red: 0.0, green: 0.29, blue: 0.68)
        case "mubi": return Color(red: 0.0, green: 0.0, blue: 0.0)
        default: return Color.gray
        }
    }
}
