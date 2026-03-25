import SwiftUI

struct GenreTagsView: View {
    let genres: [Genre]

    var body: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 8) {
                ForEach(genres) { genre in
                    Text(genre.name)
                        .font(.caption)
                        .fontWeight(.medium)
                        .foregroundStyle(Color.cineAccent)
                        .padding(.horizontal, 12)
                        .padding(.vertical, 6)
                        .background(Color.cineAccent.opacity(0.15))
                        .clipShape(Capsule())
                }
            }
        }
    }
}
