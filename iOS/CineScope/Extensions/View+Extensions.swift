import SwiftUI

extension View {
    func cardStyle() -> some View {
        self
            .background(Color.cineSecondary)
            .clipShape(RoundedRectangle(cornerRadius: 12))
    }

    func sectionHeader(_ text: String) -> some View {
        VStack(alignment: .leading, spacing: 12) {
            Text(text)
                .font(.title3)
                .fontWeight(.bold)
                .foregroundStyle(Color.cineTextPrimary)
            self
        }
    }
}
