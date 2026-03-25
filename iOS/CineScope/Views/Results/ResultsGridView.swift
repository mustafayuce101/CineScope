import SwiftUI

struct ResultsGridView: View {
    let titles: [Title]
    let isLoading: Bool
    let hasMore: Bool
    let service: MovieServiceProtocol
    let onLoadMore: () -> Void

    private let columns = [
        GridItem(.flexible(), spacing: 12),
        GridItem(.flexible(), spacing: 12)
    ]

    var body: some View {
        ScrollView {
            LazyVGrid(columns: columns, spacing: 12) {
                ForEach(titles) { title in
                    NavigationLink(value: title) {
                        TitleCardView(title: title)
                    }
                    .buttonStyle(.plain)
                    .onAppear {
                        if title == titles.last && hasMore {
                            onLoadMore()
                        }
                    }
                }
            }
            .padding(.horizontal)

            if isLoading && !titles.isEmpty {
                ProgressView()
                    .padding()
            }
        }
    }
}
