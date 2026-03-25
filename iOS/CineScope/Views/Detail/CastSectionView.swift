import SwiftUI

struct CastSectionView: View {
    let cast: [CastMember]

    var body: some View {
        ScrollView(.horizontal, showsIndicators: false) {
            HStack(spacing: 12) {
                ForEach(cast) { member in
                    VStack(spacing: 8) {
                        if let photoUrl = member.photoUrl, !photoUrl.isEmpty {
                            AsyncImage(url: URL(string: photoUrl)) { phase in
                                switch phase {
                                case .success(let image):
                                    image
                                        .resizable()
                                        .aspectRatio(contentMode: .fill)
                                case .failure, .empty:
                                    castPlaceholder
                                @unknown default:
                                    castPlaceholder
                                }
                            }
                            .frame(width: 70, height: 70)
                            .clipShape(Circle())
                        } else {
                            castPlaceholder
                                .frame(width: 70, height: 70)
                                .clipShape(Circle())
                        }

                        VStack(spacing: 2) {
                            Text(member.name)
                                .font(.caption)
                                .fontWeight(.medium)
                                .foregroundStyle(Color.cineTextPrimary)
                                .lineLimit(1)

                            Text(member.character)
                                .font(.caption2)
                                .foregroundStyle(Color.cineTextSecondary)
                                .lineLimit(1)
                        }
                    }
                    .frame(width: 80)
                }
            }
        }
        .sectionHeader("Cast")
    }

    private var castPlaceholder: some View {
        ZStack {
            Color.cineSecondary
            Image(systemName: "person.fill")
                .foregroundStyle(Color.cineTextSecondary)
        }
    }
}
