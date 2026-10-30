using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey;

using MediatR;

using Minio;
using Minio.DataModel.Args;

namespace Finanzauto.Plaza.API.Services
{
    public class MinioService : IMinioService
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MinioService> _logger;
        private IMinioClient? _client;
        private string? _bucketName;
        private bool _initialized;

        public MinioService(IMediator mediator, ILogger<MinioService> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        private async Task<string?> GetConfigAsync(string key)
        {
            try
            {
                return (await _mediator.Send(new GetConfigurationByKeyQuery(key)))?.Value;
            }
            catch (NotFoundException)
            {
                return null;
            }
        }

        private async Task<(IMinioClient client, string bucket)> GetClientAsync()
        {
            if (_initialized)
                return (_client!, _bucketName!);

            var endpoint = await GetConfigAsync("MinioEndpoint");
            var accessKey = await GetConfigAsync("MinioAccessKey");
            var secretKey = await GetConfigAsync("MinioSecretKey");
            var bucket = await GetConfigAsync("MinioBucketName");
            var useSsl = await GetConfigAsync("MinioUseSSL");
            var timeout = await GetConfigAsync("MinioTimeOutInSeconds");

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(accessKey)
                || string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(bucket))
                throw new BadRequestException("La integración con MinIO no está configurada (MinioEndpoint/MinioAccessKey/MinioSecretKey/MinioBucketName en Configurations).");

            var endpointClean = endpoint
                .Replace("https://", "", StringComparison.OrdinalIgnoreCase)
                .Replace("http://", "", StringComparison.OrdinalIgnoreCase)
                .TrimEnd('/');

            var builder = new MinioClient()
                .WithEndpoint(endpointClean)
                .WithCredentials(accessKey, secretKey);

            if (bool.TryParse(useSsl, out var ssl) && ssl)
                builder = builder.WithSSL();

            if (int.TryParse(timeout, out var timeoutSeconds))
                builder = builder.WithTimeout(timeoutSeconds * 1000);

            _client = builder.Build();
            _bucketName = bucket;
            _initialized = true;

            return (_client, _bucketName);
        }

        public async Task<string> UploadFileAsync(Stream stream, string objectKey, string contentType, CancellationToken cancellationToken = default)
        {
            var (client, bucket) = await GetClientAsync();

            await EnsureBucketExistsAsync(client, bucket, cancellationToken);

            if (stream.CanSeek) stream.Position = 0;

            await client.PutObjectAsync(new PutObjectArgs()
                .WithBucket(bucket)
                .WithObject(objectKey)
                .WithStreamData(stream)
                .WithObjectSize(stream.Length)
                .WithContentType(contentType), cancellationToken);

            var stat = await client.StatObjectAsync(new StatObjectArgs()
                .WithBucket(bucket)
                .WithObject(objectKey), cancellationToken);

            if (stat is null || stat.Size != stream.Length)
                throw new Exception($"El archivo {objectKey} no quedó persistido correctamente en MinIO");

            _logger.LogInformation("Archivo {ObjectKey} subido al bucket {Bucket} ({Size} bytes)", objectKey, bucket, stat.Size);

            return objectKey;
        }

        public async Task<string> GetPresignedUrlAsync(string objectKey, int expiryInSeconds = 3600, CancellationToken cancellationToken = default)
        {
            var (client, bucket) = await GetClientAsync();

            return await client.PresignedGetObjectAsync(new PresignedGetObjectArgs()
                .WithBucket(bucket)
                .WithObject(objectKey)
                .WithExpiry(expiryInSeconds));
        }

        public async Task<(Stream file, string contentType)> DownloadFileAsync(string objectKey, CancellationToken cancellationToken = default)
        {
            var (client, bucket) = await GetClientAsync();

            var memoryStream = new MemoryStream();
            try
            {
                await client.GetObjectAsync(new GetObjectArgs()
                    .WithBucket(bucket)
                    .WithObject(objectKey)
                    .WithCallbackStream(async (stream, ct) =>
                    {
                        await stream.CopyToAsync(memoryStream, ct);
                    }), cancellationToken);

                var stat = await client.StatObjectAsync(new StatObjectArgs()
                    .WithBucket(bucket)
                    .WithObject(objectKey), cancellationToken);

                memoryStream.Position = 0;
                return (memoryStream, stat?.ContentType ?? "application/octet-stream");
            }
            catch (Exception ex)
            {
                memoryStream.Dispose();
                _logger.LogError(ex, "Error descargando {ObjectKey} del bucket {Bucket} de MinIO", objectKey, bucket);
                throw new BadRequestException($"No fue posible descargar el documento del gestor documental: {ex.Message}");
            }
        }

        public async Task DeleteFileAsync(string objectKey, CancellationToken cancellationToken = default)
        {
            var (client, bucket) = await GetClientAsync();

            await client.RemoveObjectAsync(new RemoveObjectArgs()
                .WithBucket(bucket)
                .WithObject(objectKey), cancellationToken);
        }

        private async Task EnsureBucketExistsAsync(IMinioClient client, string bucket, CancellationToken cancellationToken)
        {
            try
            {
                var exists = await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucket), cancellationToken);

                if (!exists)
                    await client.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucket), cancellationToken);
            }
            catch (Exception ex)
            {
                // Best-effort: si el usuario S3 no tiene permiso para crear/listar buckets,
                // dejamos que PutObject falle con un error más específico.
                _logger.LogWarning(ex, "No fue posible verificar/crear el bucket '{Bucket}' en MinIO.", bucket);
            }
        }
    }
}
