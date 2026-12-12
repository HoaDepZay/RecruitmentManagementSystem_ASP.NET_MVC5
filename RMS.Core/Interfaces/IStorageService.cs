using System.IO;
using System.Threading.Tasks;

namespace RMS.Core.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder = "cvs");
        Task<Stream> GetFileStreamAsync(string objectName);
        Task<bool> DeleteFileAsync(string objectName);
        Task<string> GetPresignedUrlAsync(string objectName, int expiryInSeconds = 3600);
        Task EnsureBucketExistsAsync();
    }
}
