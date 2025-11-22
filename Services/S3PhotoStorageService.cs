using System.IO;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;

namespace Runtag.Services;

public class S3PhotoStorageService : IPhotoStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;

    public S3PhotoStorageService(IAmazonS3 s3Client, IConfiguration configuration)
    {
        _s3Client = s3Client;
        _bucketName = configuration["S3:BucketName"]
                      ?? throw new InvalidOperationException("S3:BucketName configuration is missing");
    }

    public Task<(string UploadUrl, string ObjectKey)> GenerateUploadUrlAsync(
        Guid eventId,
        string eventName,
        Guid photographerUserId,
        string fileName,
        string contentType,
        TimeSpan? expiresIn = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("File name is required", nameof(fileName));
        }

        var prefix = BuildPrefix(eventId, eventName, photographerUserId);
        var objectKey = $"{prefix}{fileName}";

        var duration = expiresIn ?? TimeSpan.FromMinutes(10);

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = objectKey,
            Verb = HttpVerb.PUT,
            Expires = DateTime.UtcNow.Add(duration),
            ContentType = contentType
        };

        var url = _s3Client.GetPreSignedURL(request);
        return Task.FromResult((url, objectKey));
    }

    public Task<string> GenerateViewUrlAsync(string objectKey, TimeSpan? expiresIn = null)
    {
        if (string.IsNullOrWhiteSpace(objectKey))
        {
            throw new ArgumentException("Object key is required", nameof(objectKey));
        }

        var duration = expiresIn ?? TimeSpan.FromMinutes(10);

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = objectKey,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.Add(duration)
        };

        var url = _s3Client.GetPreSignedURL(request);
        return Task.FromResult(url);
    }

    public async Task DeleteAsync(string objectKey)
    {
        if (string.IsNullOrWhiteSpace(objectKey))
        {
            throw new ArgumentException("Object key is required", nameof(objectKey));
        }

        var request = new DeleteObjectRequest
        {
            BucketName = _bucketName,
            Key = objectKey
        };

        await _s3Client.DeleteObjectAsync(request);
    }

    public Task<(string UploadUrl, string ObjectKey)> GenerateParticipantSelfieUploadUrlAsync(
        Guid participantUserId,
        string fileName,
        string contentType,
        TimeSpan? expiresIn = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("File name is required", nameof(fileName));
        }

        var safeFileName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
        {
            safeFileName = $"selfie_{Guid.NewGuid():N}.jpg";
        }

        var objectKey = $"participant/selfie/{participantUserId}/{safeFileName}";
        var duration = expiresIn ?? TimeSpan.FromMinutes(5);

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = objectKey,
            Verb = HttpVerb.PUT,
            Expires = DateTime.UtcNow.Add(duration),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType
        };

        var url = _s3Client.GetPreSignedURL(request);
        return Task.FromResult((url, objectKey));
    }

    private static string BuildPrefix(Guid eventId, string eventName, Guid photographerUserId)
    {
        var safeEventName = Slugify(eventName);
        return $"{safeEventName}_{eventId}/" + photographerUserId + "/";
    }

    private static string Slugify(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "event";
        }

        var cleaned = new string(value
            .ToLowerInvariant()
            .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-')
            .ToArray());

        cleaned = string.Join('-', cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        return cleaned.Length > 80 ? cleaned[..80] : cleaned;
    }
}
