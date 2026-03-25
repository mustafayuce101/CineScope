import Foundation

@MainActor
final class TitleDetailViewModel: ObservableObject {
    @Published var title: Title?
    @Published var trailers: [Trailer] = []
    @Published var availability: [StreamingAvailability] = []
    @Published var isLoading = false
    @Published var errorMessage: String?

    private let titleId: String
    private let service: MovieServiceProtocol

    init(titleId: String, service: MovieServiceProtocol) {
        self.titleId = titleId
        self.service = service
    }

    init(title: Title, service: MovieServiceProtocol) {
        self.titleId = title.contentItemId
        self.title = title
        self.trailers = title.trailers
        self.availability = title.streamingAvailability
        self.service = service
    }

    func loadDetail() async {
        guard title == nil else { return }

        isLoading = true
        errorMessage = nil

        do {
            async let fetchedTitle = service.getTitleDetail(id: titleId)
            async let fetchedTrailers = service.getTrailers(titleId: titleId)
            async let fetchedAvailability = service.getStreamingAvailability(titleId: titleId)

            let (t, tr, av) = try await (fetchedTitle, fetchedTrailers, fetchedAvailability)
            title = t
            trailers = tr
            availability = av
        } catch {
            errorMessage = error.localizedDescription
        }

        isLoading = false
    }
}
