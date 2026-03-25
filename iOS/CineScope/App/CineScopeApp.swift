import SwiftUI

@main
struct CineScopeApp: App {
    private let movieService: MovieServiceProtocol

    init() {
        // Use API service pointing to local Orchard Core CMS.
        // Change this URL to your deployed CMS instance in production.
        movieService = APIMovieService(baseURL: "http://localhost:5050")
    }

    var body: some Scene {
        WindowGroup {
            ContentView(service: movieService)
        }
    }
}
