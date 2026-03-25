import SwiftUI

struct SearchView: View {
    @StateObject private var viewModel: SearchViewModel
    let service: MovieServiceProtocol

    init(service: MovieServiceProtocol) {
        self.service = service
        _viewModel = StateObject(wrappedValue: SearchViewModel(service: service))
    }

    var body: some View {
        VStack(spacing: 0) {
            SearchBarView(text: $viewModel.searchQuery)
                .padding(.horizontal)
                .padding(.top, 8)
                .padding(.bottom, 12)

            if let error = viewModel.errorMessage {
                ErrorView(message: error) {
                    Task { await viewModel.loadMore() }
                }
            } else if viewModel.isLoading && viewModel.results.isEmpty {
                LoadingView(message: "Searching...")
            } else if viewModel.hasSearched && viewModel.results.isEmpty {
                emptyState
            } else if !viewModel.results.isEmpty {
                ResultsGridView(
                    titles: viewModel.results,
                    isLoading: viewModel.isLoading,
                    hasMore: viewModel.hasMoreResults,
                    service: service,
                    onLoadMore: {
                        Task { await viewModel.loadMore() }
                    }
                )
            } else if viewModel.isLoadingPopular {
                LoadingView(message: "Loading popular titles...")
            } else if !viewModel.popularTitles.isEmpty {
                popularSection
            } else {
                discoverPrompt
            }
        }
        .background(Color.cinePrimary)
        .navigationTitle("CineScope")
        .navigationBarTitleDisplayMode(.large)
    }

    private var emptyState: some View {
        VStack(spacing: 16) {
            Image(systemName: "magnifyingglass")
                .font(.system(size: 48))
                .foregroundStyle(Color.cineTextSecondary.opacity(0.5))
            Text("No results found")
                .font(.headline)
                .foregroundStyle(Color.cineTextPrimary)
            Text("Try a different search term")
                .font(.subheadline)
                .foregroundStyle(Color.cineTextSecondary)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
    }

    private var categoriesSection: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 10) {
                ForEach(viewModel.genres) { genre in
                    Button {
                        viewModel.selectGenre(genre)
                    } label: {
                        Text(genre.name)
                            .font(.subheadline)
                            .fontWeight(.medium)
                            .padding(.horizontal, 14)
                            .padding(.vertical, 8)
                            .background(
                                viewModel.selectedGenre?.contentItemId == genre.contentItemId
                                    ? Color.cineAccent
                                    : Color.cineSecondary
                            )
                            .foregroundStyle(
                                viewModel.selectedGenre?.contentItemId == genre.contentItemId
                                    ? Color.white
                                    : Color.cineTextPrimary
                            )
                            .clipShape(Capsule())
                    }
                    .buttonStyle(.plain)
                }
            }
            .padding(.horizontal)
        }
    }

    private var popularSection: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 16) {
                if !viewModel.genres.isEmpty {
                    categoriesSection
                        .padding(.top, 4)
                }

                Text(viewModel.selectedGenre != nil ? viewModel.selectedGenre!.name : "Popular Titles")
                    .font(.title3)
                    .fontWeight(.bold)
                    .foregroundStyle(Color.cineTextPrimary)
                    .padding(.horizontal)

                if viewModel.isLoadingPopular {
                    LoadingView(message: "Loading...")
                        .frame(height: 200)
                } else if viewModel.popularTitles.isEmpty {
                    Text("No titles found in this category")
                        .font(.subheadline)
                        .foregroundStyle(Color.cineTextSecondary)
                        .frame(maxWidth: .infinity)
                        .padding(.top, 40)
                } else {
                    LazyVGrid(columns: [
                        GridItem(.flexible(), spacing: 12),
                        GridItem(.flexible(), spacing: 12)
                    ], spacing: 16) {
                        ForEach(viewModel.popularTitles) { title in
                            NavigationLink(value: title) {
                                TitleCardView(title: title)
                            }
                            .buttonStyle(.plain)
                        }
                    }
                    .padding(.horizontal)
                }
            }
        }
    }

    private var discoverPrompt: some View {
        VStack(spacing: 20) {
            Spacer()
            Image(systemName: "popcorn")
                .font(.system(size: 56))
                .foregroundStyle(Color.cineAccent.opacity(0.6))
            Text("Discover Movies & Series")
                .font(.title2)
                .fontWeight(.bold)
                .foregroundStyle(Color.cineTextPrimary)
            Text("Search for your favorite titles to see\nwhere they're streaming")
                .font(.subheadline)
                .foregroundStyle(Color.cineTextSecondary)
                .multilineTextAlignment(.center)
            Spacer()
        }
        .frame(maxWidth: .infinity)
    }
}
