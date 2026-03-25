using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace OrchardCore.CineScope.Services.Storage;

public class CineScopeS3Options
{
    public string BucketName { get; set; }
    public string Region { get; set; }
    public string BasePath { get; set; }
    public string CdnBaseUrl { get; set; }

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(BucketName) && !string.IsNullOrWhiteSpace(Region);
    }
}

public sealed class S3MediaStorageProvider : IMediaStorageProvider
{
    private readonly IAmazonS3 _s3Client;
    private readonly CineScopeS3Options _options;
    private readonly ILogger<S3MediaStorageProvider> _logger;

    public S3MediaStorageProvider(
        IAmazonS3 s3Client,
        IOptions<CineScopeS3Options> options,
        ILogger<S3MediaStorageProvider> logger)
    {
        _s3Client = s3Client;
        _options = options.Value;
        _logger = logger;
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

        var key = CombinePath(_options.BasePath, path);

        if (!string.IsNullOrWhiteSpace(_options.CdnBaseUrl))
        {
            return Task.FromResult($"{_options.CdnBaseUrl.TrimEnd('/')}/{key.TrimStart('/')}");
        }

        // Construct the S3 URL directly.
        var url = $"https://{_options.BucketName}.s3.{_options.Region}.amazonaws.com/{key.TrimStart('/')}";
        return Task.FromResult(url);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        var key = CombinePath(_options.BasePath, fileName);

        var request = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = contentType,
        };

        try
        {
            await _s3Client.PutObjectAsync(request);
            _logger.LogInformation("Uploaded {FileName} to S3 bucket {BucketName}", fileName, _options.BucketName);
            return key;
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "Failed to upload {FileName} to S3 bucket {BucketName}", fileName, _options.BucketName);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string path)
    {
        var key = CombinePath(_options.BasePath, path);

        try
        {
            await _s3Client.DeleteObjectAsync(_options.BucketName, key);
            return true;
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "Failed to delete {Path} from S3 bucket {BucketName}", path, _options.BucketName);
            return false;
        }
    }

    public async Task<bool> ExistsAsync(string path)
    {
        var key = CombinePath(_options.BasePath, path);

        try
        {
            await _s3Client.GetObjectMetadataAsync(_options.BucketName, key);
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    private static string CombinePath(string basePath, string path)
    {
        if (string.IsNullOrWhiteSpace(basePath))
        {
            return path.TrimStart('/');
        }

        return $"{basePath.Trim('/')}/{path.TrimStart('/')}";
    }
}
