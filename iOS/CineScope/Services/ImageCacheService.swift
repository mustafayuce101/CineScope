import SwiftUI

actor ImageCacheService {
    static let shared = ImageCacheService()
    private var cache = NSCache<NSString, UIImage>()

    private init() {
        cache.countLimit = 100
        cache.totalCostLimit = 50 * 1024 * 1024
    }

    func image(for url: String) -> UIImage? {
        cache.object(forKey: NSString(string: url))
    }

    func store(_ image: UIImage, for url: String) {
        cache.setObject(image, forKey: NSString(string: url))
    }
}
