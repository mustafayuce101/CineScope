import SwiftUI

struct StreamingAvailabilityView: View {
    let availability: [StreamingAvailability]

    var body: some View {
        VStack(spacing: 8) {
            ForEach(availability) { item in
                StreamingPlatformBadge(
                    provider: item.provider,
                    watchUrl: item.watchUrl
                )
            }
        }
        .sectionHeader("Where to Watch")
    }
}
