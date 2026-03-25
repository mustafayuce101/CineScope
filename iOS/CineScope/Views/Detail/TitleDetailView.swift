import SwiftUI

struct TitleDetailView: View {
    @StateObject private var viewModel: TitleDetailViewModel

    init(title: Title, service: MovieServiceProtocol) {
        _viewModel = StateObject(wrappedValue: TitleDetailViewModel(title: title, service: service))
    }

    init(titleId: String, service: MovieServiceProtocol) {
        _viewModel = StateObject(wrappedValue: TitleDetailViewModel(titleId: titleId, service: service))
    }

    var body: some View {
        Group {
            if let title = viewModel.title {
                contentView(title)
            } else if viewModel.isLoading {
                LoadingView(message: "Loading details...")
            } else if let error = viewModel.errorMessage {
                ErrorView(message: error) {
                    Task { await viewModel.loadDetail() }
                }
            }
        }
        .background(Color.cinePrimary)
        .navigationBarTitleDisplayMode(.inline)
        .task {
            await viewModel.loadDetail()
        }
    }

    @ViewBuilder
    private func contentView(_ title: Title) -> some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                heroSection(title)
                detailContent(title)
            }
        }
    }

    @ViewBuilder
    private func heroSection(_ title: Title) -> some View {
        ZStack(alignment: .bottomLeading) {
            if let backdropUrl = title.backdropUrl {
                AsyncImage(url: URL(string: backdropUrl)) { phase in
                    switch phase {
                    case .success(let image):
                        image
                            .resizable()
                            .aspectRatio(contentMode: .fill)
                    default:
                        Color.cineSecondary
                    }
                }
                .frame(height: 280)
                .clipped()
                .overlay(
                    LinearGradient(
                        colors: [.clear, Color.cinePrimary.opacity(0.8), Color.cinePrimary],
                        startPoint: .top,
                        endPoint: .bottom
                    )
                )
            }

            HStack(alignment: .bottom, spacing: 16) {
                PosterImageView(url: title.posterUrl, width: 110, height: 165)
                    .shadow(color: .black.opacity(0.5), radius: 8, x: 0, y: 4)

                VStack(alignment: .leading, spacing: 6) {
                    Text(title.title)
                        .font(.title2)
                        .fontWeight(.bold)
                        .foregroundStyle(Color.cineTextPrimary)

                    if let originalTitle = title.originalTitle, originalTitle != title.title {
                        Text(originalTitle)
                            .font(.subheadline)
                            .foregroundStyle(Color.cineTextSecondary)
                            .italic()
                    }

                    HStack(spacing: 8) {
                        Text(String(title.releaseYear))
                        if title.isMovie, let runtime = title.runtimeFormatted {
                            Text("·")
                            Text(runtime)
                        }
                        if title.isSeries, let info = title.seriesInfo {
                            Text("·")
                            Text(info)
                        }
                    }
                    .font(.caption)
                    .foregroundStyle(Color.cineTextSecondary)

                    RatingBadgeView(rating: title.rating)
                }
            }
            .padding(.horizontal)
            .padding(.bottom, 16)
        }
    }

    @ViewBuilder
    private func detailContent(_ title: Title) -> some View {
        VStack(alignment: .leading, spacing: 24) {
            GenreTagsView(genres: title.genres)

            if !title.directors.isEmpty {
                infoRow(label: "Director\(title.directors.count > 1 ? "s" : "")",
                        value: title.directors.joined(separator: ", "))
            }

            if !title.creators.isEmpty {
                infoRow(label: "Creator\(title.creators.count > 1 ? "s" : "")",
                        value: title.creators.joined(separator: ", "))
            }

            Text(title.overview)
                .font(.body)
                .foregroundStyle(Color.cineTextSecondary)
                .lineSpacing(4)
                .sectionHeader("Overview")

            if !viewModel.availability.isEmpty {
                StreamingAvailabilityView(availability: viewModel.availability)
            }

            if !title.cast.isEmpty {
                CastSectionView(cast: title.cast)
            }

            if !viewModel.trailers.isEmpty {
                TrailerSectionView(trailers: viewModel.trailers)
            }
        }
        .padding(.horizontal)
        .padding(.top, 16)
        .padding(.bottom, 32)
    }

    private func infoRow(label: String, value: String) -> some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(label)
                .font(.caption)
                .fontWeight(.semibold)
                .foregroundStyle(Color.cineTextSecondary)
            Text(value)
                .font(.subheadline)
                .foregroundStyle(Color.cineTextPrimary)
        }
    }
}
