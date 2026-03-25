namespace OrchardCore.CineScope.Services.Storage;

public interface IMediaStorageProvider
{
    Task<string> GetUrlAsync(string path);
    Task<string> UploadAsync(Stream fileStream, string fileName, string contentType);
    Task<bool> DeleteAsync(string path);
    Task<bool> ExistsAsync(string path);
}
