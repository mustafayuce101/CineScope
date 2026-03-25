import SwiftUI

struct ErrorView: View {
    let message: String
    var retryAction: (() -> Void)?

    var body: some View {
        VStack(spacing: 16) {
            Image(systemName: "exclamationmark.triangle")
                .font(.system(size: 40))
                .foregroundStyle(Color.cineAccent)

            Text(message)
                .font(.subheadline)
                .foregroundStyle(Color.cineTextSecondary)
                .multilineTextAlignment(.center)
                .padding(.horizontal, 32)

            if let retryAction {
                Button("Try Again", action: retryAction)
                    .font(.subheadline.weight(.semibold))
                    .foregroundStyle(Color.cineAccent)
                    .padding(.horizontal, 24)
                    .padding(.vertical, 10)
                    .background(Color.cineAccent.opacity(0.15))
                    .clipShape(Capsule())
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
    }
}
