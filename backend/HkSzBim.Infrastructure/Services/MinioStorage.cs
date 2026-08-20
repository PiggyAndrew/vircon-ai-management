using HkSzBim.Application.Interfaces;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel;

namespace HkSzBim.Infrastructure.Services;

public class MinioStorage : IStorageService
{
    private readonly IMinioClient _client;
    private readonly MinioOptions _options;
    private bool _bucketReady;

    public MinioStorage(IOptions<MinioOptions> options)
    {
        _options = options.Value;
        _client = new MinioClient()
            .WithEndpoint(_options.Endpoint)
            .WithCredentials(_options.AccessKey, _options.SecretKey)
            .WithSSL(_options.UseSSL)
            .Build();
    }

    private async Task EnsureBucketAsync(CancellationToken ct = default)
    {
        if (_bucketReady) return;

        var exists = await _client.BucketExistsAsync(new BucketExistsArgs().WithBucket(_options.Bucket), ct);
        if (!exists)
            await _client.MakeBucketAsync(new MakeBucketArgs().WithBucket(_options.Bucket), ct);

        _bucketReady = true;
    }

    public async Task<string> UploadAsync(string objectKey, Stream content, string contentType, long size, CancellationToken ct = default)
    {
        await EnsureBucketAsync(ct);
        await _client.PutObjectAsync(
            new PutObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectKey)
                .WithStreamData(content)
                .WithObjectSize(size)
                .WithContentType(string.IsNullOrEmpty(contentType) ? "application/octet-stream" : contentType),
            ct);

        return objectKey;
    }

    public async Task<string> GetUrlAsync(string objectKey, CancellationToken ct = default)
    {
        return await _client.PresignedGetObjectAsync(
            new PresignedGetObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectKey)
                .WithExpiry(3600));
    }

    public async Task DeleteAsync(string objectKey, CancellationToken ct = default)
    {
        await _client.RemoveObjectAsync(
            new RemoveObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectKey),
            ct);
    }
}