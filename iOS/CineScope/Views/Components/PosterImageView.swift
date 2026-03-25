import SwiftUI

struct PosterImageView: View {
    let url: String
    var width: CGFloat = 120
    var height: CGFloat = 180

    var body: some View {
        AsyncImage(url: URL(string: url)) { phase in
            switch phase {
            case .success(let image):
                image
                    .resizable()
                    .aspectRatio(contentMode: .fill)
            case .failure:
                posterPlaceholder
            case .empty:
                ProgressView()
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                    .background(Color.cineSecondary)
            @unknown default:
                posterPlaceholder
            }
        }
        .frame(width: width, height: height)
        .clipShape(RoundedRectangle(cornerRadius: 8))
    }

    private var posterPlaceholder: some View {
        ZStack {
            Color.cineSecondary
            Image(systemName: "film")
                .font(.title)
                .foregroundStyle(Color.cineTextSecondary)
        }
    }
}
