import SwiftUI

struct SearchBarView: View {
    @Binding var text: String
    @FocusState private var isFocused: Bool

    var body: some View {
        HStack(spacing: 10) {
            Image(systemName: "magnifyingglass")
                .foregroundStyle(Color.cineTextSecondary)

            TextField("Search movies & series...", text: $text)
                .foregroundStyle(Color.cineTextPrimary)
                .autocorrectionDisabled()
                .textInputAutocapitalization(.never)
                .focused($isFocused)

            if !text.isEmpty {
                Button {
                    text = ""
                } label: {
                    Image(systemName: "xmark.circle.fill")
                        .foregroundStyle(Color.cineTextSecondary)
                }
            }
        }
        .padding(12)
        .background(Color.cineSecondary)
        .clipShape(RoundedRectangle(cornerRadius: 12))
        .onAppear { isFocused = true }
    }
}
