import SwiftUI

struct TitleCardView: View {
    let title: Title

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            ZStack(alignment: .topTrailing) {
                PosterImageView(
                    url: title.posterUrl,
                    width: .infinity,
                    height: 220
                )
                .frame(maxWidth: .infinity)
                .clipped()

                RatingBadgeView(rating: title.rating, size: 12)
                    .padding(8)
            }

            VStack(alignment: .leading, spacing: 4) {
                Text(title.title)
                    .font(.subheadline)
                    .fontWeight(.semibold)
                    .foregroundStyle(Color.cineTextPrimary)
                    .lineLimit(2)

                HStack(spacing: 6) {
                    Text(String(title.releaseYear))
                        .font(.caption)
                        .foregroundStyle(Color.cineTextSecondary)

                    if title.isMovie, let runtime = title.runtimeFormatted {
                        Text("·")
                            .foregroundStyle(Color.cineTextSecondary)
                        Text(runtime)
                            .font(.caption)
                            .foregroundStyle(Color.cineTextSecondary)
                    }

                    if title.isSeries, let seasons = title.numberOfSeasons {
                        Text("·")
                            .foregroundStyle(Color.cineTextSecondary)
                        Text("\(seasons)S")
                            .font(.caption)
                            .foregroundStyle(Color.cineTextSecondary)
                    }
                }

                HStack(spacing: 4) {
                    Image(systemName: title.isMovie ? "film" : "tv")
                        .font(.caption2)
                        .foregroundStyle(Color.cineAccent)
                    Text(title.contentType.rawValue)
                        .font(.caption2)
                        .foregroundStyle(Color.cineAccent)
                }
            }
            .padding(10)
        }
        .background(Color.cineSecondary)
        .clipShape(RoundedRectangle(cornerRadius: 12))
    }
}
