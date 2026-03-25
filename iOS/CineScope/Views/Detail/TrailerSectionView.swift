import SwiftUI

struct TrailerSectionView: View {
    let trailers: [Trailer]

    var body: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 12) {
                ForEach(trailers) { trailer in
                    Button {
                        openTrailer(trailer)
                    } label: {
                        VStack(alignment: .leading, spacing: 8) {
                            ZStack {
                                if let thumbnailUrl = trailer.effectiveThumbnailUrl {
                                    AsyncImage(url: URL(string: thumbnailUrl)) { phase in
                                        switch phase {
                                        case .success(let image):
                                            image
                                                .resizable()
                                                .aspectRatio(contentMode: .fill)
                                        default:
                                            trailerPlaceholder
                                        }
                                    }
                                } else {
                                    trailerPlaceholder
                                }

                                Image(systemName: "play.circle.fill")
                                    .font(.system(size: 36))
                                    .foregroundStyle(.white.opacity(0.9))
                                    .shadow(radius: 4)
                            }
                            .frame(width: 200, height: 112)
                            .clipShape(RoundedRectangle(cornerRadius: 8))

                            VStack(alignment: .leading, spacing: 2) {
                                Text(trailer.title)
                                    .font(.caption)
                                    .fontWeight(.medium)
                                    .foregroundStyle(Color.cineTextPrimary)
                                    .lineLimit(1)

                                Text(trailer.type)
                                    .font(.caption2)
                                    .foregroundStyle(Color.cineTextSecondary)
                            }
                        }
                        .frame(width: 200)
                    }
                    .buttonStyle(.plain)
                }
            }
        }
        .sectionHeader("Trailers")
    }

    private var trailerPlaceholder: some View {
        ZStack {
            Color.cineSecondary
            Image(systemName: "play.rectangle")
                .font(.title2)
                .foregroundStyle(Color.cineTextSecondary)
        }
    }

    private func openTrailer(_ trailer: Trailer) {
        guard let url = URL(string: trailer.url) else { return }
        UIApplication.shared.open(url)
    }
}
