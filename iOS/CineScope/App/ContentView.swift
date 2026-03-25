import SwiftUI

struct ContentView: View {
    let service: MovieServiceProtocol

    var body: some View {
        NavigationStack {
            SearchView(service: service)
                .navigationDestination(for: Title.self) { title in
                    TitleDetailView(title: title, service: service)
                }
        }
        .preferredColorScheme(.dark)
        .tint(Color.cineAccent)
    }
}
