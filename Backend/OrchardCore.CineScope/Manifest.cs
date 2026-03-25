using OrchardCore.Modules.Manifest;

[assembly: Module(
    Name = "CineScope",
    Author = "CineScope Team",
    Website = "https://cinescope.app",
    Version = "1.0.0"
)]

[assembly: Feature(
    Id = "OrchardCore.CineScope",
    Name = "CineScope - Movie & TV Discovery",
    Description = "Provides content types, API endpoints, and services for a movie and TV series discovery platform.",
    Category = "Content Management",
    Dependencies =
    [
        "OrchardCore.Contents",
        "OrchardCore.ContentFields",
        "OrchardCore.Title",
        "OrchardCore.Media",
    ]
)]
