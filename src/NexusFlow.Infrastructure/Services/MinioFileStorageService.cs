using Microsoft.Extensions.Configuration;
using Minio;
using Minio.DataModel.Args;
using NexusFlow.Application.Common.Interfaces;

namespace NexusFlow.Infrastructure.Services;

public class MinioFileStorageService : IFileStorageService
{
    private readonly IMinioClient _minioClient;
    private readonly string _bucketName;

    public MinioFileStorageService(IConfiguration configuration)
    {
        var endpoint = configuration["MinIO:Endpoint"] ?? "localhost:9000";
        var accessKey = configuration["MinIO:AccessKey"] ?? "minioadmin";
        var secretKey = configuration["MinIO:SecretKey"] ?? "minioadmin";
        _bucketName = configuration["MinIO:BucketName"] ?? "nexusflow";

        _minioClient = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(false)  // Use true in production with proper certificates
            .Build();

        // Ensure bucket exists
        EnsureBucketExists().Wait();
    }

    private async Task EnsureBucketExists()
    {
        var bucketExistsArgs = new BucketExistsArgs()
            .WithBucket(_bucketName);
        
        bool found = await _minioClient.BucketExistsAsync(bucketExistsArgs);
        if (!found)
        {
            var makeBucketArgs = new MakeBucketArgs()
                .WithBucket(_bucketName);
            await _minioClient.MakeBucketAsync(makeBucketArgs);
        }
    }

    public async Task<string> UploadFileAsync(byte[] fileData, string fileName, string contentType)
    {
        var objectName = $"{Guid.NewGuid()}_{fileName}";
        
        using var stream = new MemoryStream(fileData);
        var putObjectArgs = new PutObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(fileData.Length)
            .WithContentType(contentType);

        await _minioClient.PutObjectAsync(putObjectArgs);

        // Return the URL (this would be the public URL in production)
        return $"/{_bucketName}/{objectName}";
    }

    public async Task<byte[]> DownloadFileAsync(string fileUrl)
    {
        var objectName = fileUrl.Replace($"/{_bucketName}/", "");
        
        using var memoryStream = new MemoryStream();
        var getObjectArgs = new GetObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName)
            .WithCallbackStream(stream => stream.CopyTo(memoryStream));

        await _minioClient.GetObjectAsync(getObjectArgs);
        return memoryStream.ToArray();
    }

    public async Task DeleteFileAsync(string fileUrl)
    {
        var objectName = fileUrl.Replace($"/{_bucketName}/", "");
        
        var removeObjectArgs = new RemoveObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName);

        await _minioClient.RemoveObjectAsync(removeObjectArgs);
    }
}
