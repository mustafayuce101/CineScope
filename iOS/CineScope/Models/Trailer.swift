import Foundation

struct Trailer: Codable, Identifiable, Hashable {
    let title: String
    let url: String
    let thumbnailUrl: String?
    let type: String

    var id: String { url }

    var youtubeId: String? {
        guard url.contains("youtube.com") || url.contains("youtu.be") else { return nil }
        if url.contains("youtu.be/") {
            return url.components(separatedBy: "youtu.be/").last?.components(separatedBy: "?").first
        }
        return URLComponents(string: url)?.queryItems?.first(where: { $0.name == "v" })?.value
    }

    var youtubeThumbnailUrl: String? {
        guard let youtubeId else { return nil }
        return "https://img.youtube.com/vi/\(youtubeId)/hqdefault.jpg"
    }

    var effectiveThumbnailUrl: String? {
        thumbnailUrl ?? youtubeThumbnailUrl
    }
}
