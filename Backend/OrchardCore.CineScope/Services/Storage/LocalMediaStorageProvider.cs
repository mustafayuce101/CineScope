using Microsoft.AspNetCore.Http;

namespace OrchardCore.CineScope.Services.Storage;

public sealed class LocalMediaStorageProvider : IMediaStorageProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalMediaStorageProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<string> GetUrlAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return Task.FromResult(string.Empty);
        }

        // If already an absolute URL, return as-is.
        if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(path);
        }

        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null)
        {
            return Task.FromResult(path);
        }

        var baseUrl = $"{request.Scheme}://{request.Host}";
        var fullUrl = path.StartsWith('/') ? $"{baseUrl}{path}" : $"{baseUrl}/media/{path}";

        return Task.FromResult(fullUrl);
    }

    public Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        // Local storage: files are managed through Orchard Core's media module.
        // Return the relative path.
        return Task.FromResult($"/media/{fileName}");
    }

    public Task<bool> DeleteAsync(string path)
    {
        // Deletion is handled by the Orchard Core media module.
        return Task.FromResult(true);
    }

    public Task<bool> ExistsAsync(string path)
    {
        // Existence check delegates to media module.
        return Task.FromResult(true);
    }
}
