namespace NexusFlow.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(byte[] fileData, string fileName, string contentType);
    Task<byte[]> DownloadFileAsync(string fileUrl);
    Task DeleteFileAsync(string fileUrl);
}
