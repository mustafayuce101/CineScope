import Foundation

enum TitleType: String, Codable, CaseIterable {
    case movie = "Movie"
    case series = "Series"
}

struct Title: Codable, Identifiable, Hashable {
    let contentItemId: String
    let contentType: TitleType
    let displayText: String
    let moviePart: MoviePartData
    let trailerPart: TrailerPartData?
    let streamingAvailabilityPart: StreamingAvailabilityPartData?

    var id: String { contentItemId }

    var title: String { displayText }
    var originalTitle: String? { moviePart.originalTitle }
    var releaseYear: Int { moviePart.releaseYear }
    var runtime: Int? { moviePart.runtime }
    var numberOfSeasons: Int? { moviePart.numberOfSeasons }
    var numberOfEpisodes: Int? { moviePart.numberOfEpisodes }
    var rating: Double { moviePart.rating }
    var overview: String { moviePart.overview }
    var posterUrl: String { moviePart.posterUrl }
    var backdropUrl: String? { moviePart.backdropUrl }
    var directors: [String] { moviePart.directors }
    var creators: [String] { moviePart.creators ?? [] }
    var cast: [CastMember] { moviePart.cast }
    var genres: [Genre] { moviePart.genres }
    var trailers: [Trailer] { trailerPart?.trailers ?? [] }
    var streamingAvailability: [StreamingAvailability] { streamingAvailabilityPart?.availability ?? [] }

    var isMovie: Bool { contentType == .movie }
    var isSeries: Bool { contentType == .series }

    var runtimeFormatted: String? {
        guard let runtime else { return nil }
        let hours = runtime / 60
        let minutes = runtime % 60
        if hours > 0 {
            return "\(hours)h \(minutes)m"
        }
        return "\(minutes)m"
    }

    var seriesInfo: String? {
        guard isSeries else { return nil }
        var parts: [String] = []
        if let seasons = numberOfSeasons {
            parts.append("\(seasons) Season\(seasons == 1 ? "" : "s")")
        }
        if let episodes = numberOfEpisodes {
            parts.append("\(episodes) Episodes")
        }
        return parts.isEmpty ? nil : parts.joined(separator: " · ")
    }

    func hash(into hasher: inout Hasher) {
        hasher.combine(contentItemId)
    }

    static func == (lhs: Title, rhs: Title) -> Bool {
        lhs.contentItemId == rhs.contentItemId
    }
}

struct MoviePartData: Codable {
    let originalTitle: String?
    let releaseYear: Int
    let runtime: Int?
    let numberOfSeasons: Int?
    let numberOfEpisodes: Int?
    let rating: Double
    let overview: String
    let posterUrl: String
    let backdropUrl: String?
    let directors: [String]
    let creators: [String]?
    let cast: [CastMember]
    let genres: [Genre]
}
