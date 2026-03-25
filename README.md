# CineScope

A movie and TV show discovery platform built as an **OrchardCore CMS module** (.NET) with a native **SwiftUI iOS** client. Users search titles, browse streaming availability across providers, watch trailers, explore cast information, and discover what's playing where — all backed by a headless CMS with a full admin panel.

---

## Table of Contents

- [Architecture Overview](#architecture-overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
  - [Backend Setup](#backend-setup)
  - [iOS Setup](#ios-setup)
- [API Reference](#api-reference)
- [Storage Configuration](#storage-configuration)
- [Development Notes](#development-notes)
- [Contributing](#contributing)
- [License](#license)

---

## Architecture Overview

```
┌──────────────────────────────────────────────────────────────┐
│                      CineScope iOS App                       │
│  Search         Results Grid      Title Detail               │
│  Cast Section   Trailer Player    Streaming Availability     │
└──────────────────────┬───────────────────────────────────────┘
                       │ HTTPS
                       ▼
┌──────────────────────────────────────────────────────────────┐
│       OrchardCore CMS — OrchardCore.CineScope Module         │
│                                                              │
│  ┌───────────────────────────────────────────────────────┐  │
│  │  Minimal Endpoints API  /api/cinescope                │  │
│  │  GET /search              Full-text + type filter     │  │
│  │  GET /titles/{id}         Title detail                │  │
│  │  GET /trailers/{titleId}  Trailer list                │  │
│  │  GET /availability/{id}   Streaming options           │  │
│  │  GET /genres              Genre catalogue             │  │
│  └───────────────────────────────────────────────────────┘  │
│                                                              │
│  Content Parts: MoviePart · TrailerPart ·                    │
│                 StreamingAvailabilityPart · StreamingProvider │
│  Services:      ITitleSearchService · IStreamingAvailability │
│                 IMediaStorageProvider (Local / S3)           │
│  Indexes:       MoviePartIndex · StreamingAvailabilityIndex  │
│  Drivers:       4 Display Drivers (admin UI)                 │
└──────────────────────┬───────────────────────────────────────┘
                       │
                       ▼
          YesSql (SQLite dev / SQL Server prod)
          Local media storage (→ S3-ready)
          OrchardCore Admin UI (/admin)
```

---

## Features

### Users
- Full-text search across movie and TV titles with type filtering
- Paginated results grid with poster images and rating badges
- Title detail view: overview, genres, runtime, release year, star rating
- Cast and crew section with actor/director listings
- Trailer section with external video links
- Streaming availability — which providers carry the title and in which regions
- Streaming provider badges with branding colours
- Image caching for fast poster and backdrop loading
- Offline mode via bundled mock data (development)

### Administrators
- CMS admin panel for managing all titles, trailers, and streaming availability
- Content type editors for MoviePart, TrailerPart, StreamingAvailabilityPart, StreamingProviderPart
- Seed recipe for bootstrapping initial catalogue data
- Configurable media storage: local filesystem or Amazon S3

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend framework | ASP.NET Core + OrchardCore CMS |
| API pattern | Minimal Endpoints (no MVC controllers) |
| CMS pattern | Content Parts + Display Drivers |
| Database | YesSql with MoviePartIndex + StreamingAvailabilityIndex |
| Media storage | Local filesystem (dev) / Amazon S3 (prod) |
| iOS minimum | iOS 14+ |
| iOS framework | SwiftUI + async/await |
| iOS state | MVVM (`SearchViewModel`, `TitleDetailViewModel`) |
| iOS services | Protocol-based (`MovieServiceProtocol`) with mock + live |
| Image caching | `ImageCacheService` (NSCache-backed) |

---

## Project Structure

```
CineScope/
├── Backend/
│   └── OrchardCore.CineScope/        # OrchardCore CMS module
│       ├── Models/
│       │   ├── MoviePart.cs           # Title metadata (genres, cast, rating, runtime)
│       │   ├── TrailerPart.cs         # Array of trailer links + thumbnails
│       │   ├── StreamingAvailabilityPart.cs  # Watch options per provider + region
│       │   └── StreamingProviderPart.cs      # Provider metadata (name, logo, colour)
│       ├── Endpoints/Api/
│       │   ├── SearchEndpoint.cs       # GET /api/cinescope/search
│       │   ├── TitleDetailEndpoint.cs  # GET /api/cinescope/titles/{id}
│       │   ├── TrailersEndpoint.cs     # GET /api/cinescope/trailers/{titleId}
│       │   ├── AvailabilityEndpoint.cs # GET /api/cinescope/availability/{titleId}
│       │   └── GenresEndpoint.cs       # GET /api/cinescope/genres
│       ├── Services/
│       │   ├── ITitleSearchService.cs
│       │   ├── TitleSearchService.cs   # YesSql full-text search implementation
│       │   ├── IStreamingAvailabilityService.cs
│       │   ├── StreamingAvailabilityService.cs
│       │   └── Storage/
│       │       ├── IMediaStorageProvider.cs
│       │       ├── LocalMediaStorageProvider.cs  # Dev: local files
│       │       └── S3MediaStorageProvider.cs      # Prod: Amazon S3
│       ├── Indexes/
│       │   ├── MoviePartIndex.cs                 # Indexed: type, title, rating
│       │   └── StreamingAvailabilityIndex.cs     # Indexed: provider lookups
│       ├── Drivers/
│       │   ├── MoviePartDisplayDriver.cs
│       │   ├── TrailerPartDisplayDriver.cs
│       │   ├── StreamingAvailabilityPartDisplayDriver.cs
│       │   └── StreamingProviderPartDisplayDriver.cs
│       ├── ViewModels/                            # Admin form view models
│       ├── Views/                                 # Admin edit templates (.cshtml)
│       ├── Recipes/
│       │   └── cinescope-seed.recipe.json         # Seed data recipe
│       ├── Migrations.cs                          # Schema + content type setup
│       ├── Manifest.cs
│       └── Startup.cs                             # DI registrations
└── iOS/
    ├── CineScope.xcodeproj
    └── CineScope/
        ├── App/
        │   ├── CineScopeApp.swift      # App entry + API base URL config
        │   └── ContentView.swift       # Root navigation
        ├── Models/
        │   ├── Title.swift             # Core title model
        │   ├── SearchResult.swift      # Paginated search response
        │   ├── Trailer.swift
        │   ├── StreamingAvailability.swift
        │   ├── StreamingProvider.swift
        │   ├── Genre.swift
        │   └── CastMember.swift
        ├── Services/
        │   ├── Protocols/
        │   │   └── MovieServiceProtocol.swift  # Abstract service interface
        │   ├── API/
        │   │   ├── APIMovieService.swift       # Live HTTP implementation
        │   │   ├── NetworkManager.swift        # URLSession wrapper
        │   │   └── APIEndpoints.swift          # Endpoint URL builder
        │   ├── Mock/
        │   │   └── MockMovieService.swift      # Offline mock (uses mock_titles.json)
        │   └── ImageCacheService.swift         # Poster/backdrop NSCache
        ├── ViewModels/
        │   ├── SearchViewModel.swift           # Search state + pagination
        │   └── TitleDetailViewModel.swift      # Single title full detail
        ├── Views/
        │   ├── Search/
        │   │   ├── SearchView.swift
        │   │   └── SearchBarView.swift
        │   ├── Results/
        │   │   ├── ResultsGridView.swift
        │   │   └── TitleCardView.swift
        │   ├── Detail/
        │   │   ├── TitleDetailView.swift
        │   │   ├── CastSectionView.swift
        │   │   ├── TrailerSectionView.swift
        │   │   ├── StreamingAvailabilityView.swift
        │   │   └── GenreTagsView.swift
        │   └── Components/
        │       ├── PosterImageView.swift
        │       ├── RatingBadgeView.swift
        │       ├── StreamingPlatformBadge.swift
        │       ├── LoadingView.swift
        │       └── ErrorView.swift
        ├── Extensions/
        │   ├── Color+Extensions.swift  # Branded colour palette
        │   └── View+Extensions.swift   # Shared view modifiers
        └── Resources/
            └── mock_titles.json        # Bundled offline catalogue
```

---

## Prerequisites

### Backend
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

### iOS
- macOS 13 (Ventura) or later
- Xcode 15 or later
- iOS 14+ simulator or physical device

---

## Getting Started

### Backend Setup

`OrchardCore.CineScope` is an OrchardCore module. Add it to an OrchardCore host project:

**1. Reference the module:**
```xml
<ProjectReference Include="../OrchardCore.CineScope/OrchardCore.CineScope.csproj" />
```

**2. Enable the module and run the seed recipe via the OrchardCore admin panel to populate initial catalogue data.**

**3. Run:**
```bash
dotnet run --project YourHost.csproj
```

API base: `/api/cinescope`
Admin panel: `/admin` → Content Items → CineScope Titles

---

### iOS Setup

1. Open `iOS/CineScope.xcodeproj` in Xcode.
2. Select a simulator or connected device (iOS 14+).
3. To use the live API, update the base URL in `CineScopeApp.swift`:

```swift
private let baseURL = "http://localhost:5050/api/cinescope"
```

4. Press **Run** (`⌘R`).

The app uses `MockMovieService` by default, which serves from the bundled `mock_titles.json` — no backend required for development.

To switch to the live API, replace the service injection in `CineScopeApp.swift`:

```swift
// Mock (default)
.environmentObject(MockMovieService())

// Live API
.environmentObject(APIMovieService(baseURL: baseURL))
```

---

## API Reference

All endpoints are prefixed with `/api/cinescope`.

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/search` | Public | Search titles (`?q=`, `?type=movie\|tv`, `?page=`, `?pageSize=`) |
| `GET` | `/titles/{id}` | Public | Full title detail with cast, genres, runtime |
| `GET` | `/trailers/{titleId}` | Public | Trailer links for a title |
| `GET` | `/availability/{titleId}` | Public | Streaming providers and regions |
| `GET` | `/genres` | Public | All available genre tags |

**Search response:**
```json
{
  "items": [
    {
      "id": "...",
      "title": "Dune: Part Two",
      "type": "movie",
      "year": 2024,
      "rating": 8.5,
      "posterUrl": "https://..."
    }
  ],
  "totalCount": 42,
  "page": 1,
  "pageSize": 20
}
```

**Streaming availability response:**
```json
{
  "titleId": "...",
  "options": [
    {
      "provider": "Netflix",
      "logoUrl": "...",
      "watchUrl": "https://...",
      "type": "subscription",
      "regions": ["US", "TR", "GB"]
    }
  ]
}
```

---

## Storage Configuration

Media assets (posters, backdrops) can be stored locally or on Amazon S3.

**Local (development, default):**
```json
{
  "CineScope": {
    "Storage": "Local",
    "LocalBasePath": "App_Data/media"
  }
}
```

**Amazon S3 (production):**
```json
{
  "CineScope": {
    "Storage": "S3",
    "S3": {
      "BucketName": "cinescope-media",
      "Region": "us-east-1",
      "BaseUrl": "https://cinescope-media.s3.amazonaws.com"
    }
  }
}
```

The `IMediaStorageProvider` abstraction makes storage swappable without touching any endpoint or service logic.

---

## Development Notes

**Mock data**
`mock_titles.json` is bundled in the iOS app target. `MockMovieService` deserialises it at launch with an artificial network delay to simulate real loading states. Edit this file to add or change titles during UI development.

**Image caching**
`ImageCacheService` uses `NSCache` with a configurable cost limit. Poster and backdrop images are cached in-memory after first load and reused across navigation. The cache is keyed by URL string.

**Search pagination**
`SearchViewModel` tracks `currentPage` and `hasMoreResults`. Pull-to-refresh resets to page 1. Infinite scroll appends subsequent pages.

**Content seeding**
Run the `cinescope-seed.recipe.json` recipe from the OrchardCore admin panel (**Configuration → Recipes**) to populate the database with a starter catalogue of titles, genres, and streaming providers.

---

## Contributing

1. Fork the repository and create a feature branch from `main`.
2. Follow OrchardCore Minimal Endpoints conventions for backend changes.
3. Follow the existing MVVM + protocol-service pattern for iOS changes.
4. Open a pull request with a clear description of the change.

---

## License

This project is licensed under the [MIT License](../LICENSE).
