namespace Finanzauto.Plaza.Application.Contracts.Services
{
    public interface IMinioService
    {
        Task<string> UploadFileAsync(Stream stream, string objectKey, string contentType, CancellationToken cancellationToken = default);
        Task<string> GetPresignedUrlAsync(string objectKey, int expiryInSeconds = 3600, CancellationToken cancellationToken = default);
        Task<(Stream file, string contentType)> DownloadFileAsync(string objectKey, CancellationToken cancellationToken = default);
        Task DeleteFileAsync(string objectKey, CancellationToken cancellationToken = default);
    }
}
