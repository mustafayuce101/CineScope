import SwiftUI

struct RatingBadgeView: View {
    let rating: Double
    var size: CGFloat = 14

    var body: some View {
        HStack(spacing: 4) {
            Image(systemName: "star.fill")
                .font(.system(size: size - 2))
                .foregroundStyle(Color.cineGold)
            Text(String(format: "%.1f", rating))
                .font(.system(size: size, weight: .bold))
                .foregroundStyle(Color.cineTextPrimary)
        }
        .padding(.horizontal, 8)
        .padding(.vertical, 4)
        .background(Color.black.opacity(0.6))
        .clipShape(Capsule())
    }
}
