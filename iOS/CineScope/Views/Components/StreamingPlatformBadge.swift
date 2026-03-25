import SwiftUI

struct StreamingPlatformBadge: View {
    let provider: StreamingProvider
    let watchUrl: String?

    var body: some View {
        Button(action: openWatchUrl) {
            HStack(spacing: 8) {
                Circle()
                    .fill(provider.brandColor)
                    .frame(width: 32, height: 32)
                    .overlay(
                        Text(provider.name.prefix(1))
                            .font(.system(size: 14, weight: .bold))
                            .foregroundStyle(.white)
                    )

                VStack(alignment: .leading, spacing: 2) {
                    Text(provider.name)
                        .font(.subheadline)
                        .fontWeight(.medium)
                        .foregroundStyle(Color.cineTextPrimary)
                    Text("Watch now")
                        .font(.caption2)
                        .foregroundStyle(Color.cineTextSecondary)
                }

                Spacer()

                Image(systemName: "arrow.up.right")
                    .font(.caption)
                    .foregroundStyle(Color.cineTextSecondary)
            }
            .padding(12)
            .background(Color.cineSecondary)
            .clipShape(RoundedRectangle(cornerRadius: 10))
        }
        .buttonStyle(.plain)
    }

    private func openWatchUrl() {
        guard let watchUrl, let url = URL(string: watchUrl) else { return }
        UIApplication.shared.open(url)
    }
}
