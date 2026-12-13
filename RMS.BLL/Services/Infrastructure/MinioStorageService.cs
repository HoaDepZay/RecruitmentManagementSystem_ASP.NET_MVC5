using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using RMS.BLL.DTOs;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class MinioStorageService : IStorageService
    {
        private readonly IMinioClient _minioClient;
        private readonly MinioSettings _settings;

        public MinioStorageService() : this(Microsoft.Extensions.Options.Options.Create(new MinioSettings
        {
            Endpoint = AppConfigHelper.Get("Minio:Endpoint", AppConfigHelper.Get("MinioSettings:Endpoint", "100.109.65.2:9000")),
            AccessKey = AppConfigHelper.Get("Minio:AccessKey", AppConfigHelper.Get("MinioSettings:AccessKey", "")),
            SecretKey = AppConfigHelper.Get("Minio:SecretKey", AppConfigHelper.Get("MinioSettings:SecretKey", "")),
            BucketName = AppConfigHelper.Get("Minio:BucketName", AppConfigHelper.Get("MinioSettings:BucketName", "recruitment-management-system")),
            WithSSL = bool.TryParse(AppConfigHelper.Get("Minio:WithSSL", AppConfigHelper.Get("MinioSettings:WithSSL", "false")), out var ssl) && ssl
        })) { }

        public MinioStorageService(IOptions<MinioSettings> settings)
        {
            _settings = settings.Value;
            var endpoint = (_settings.Endpoint ?? "100.109.65.2:9000")
                .Replace("http://", "")
                .Replace("https://", "")
                .TrimEnd('/');

            IMinioClient clientBuilder = new MinioClient();
            if (endpoint.Contains(":"))
            {
                var parts = endpoint.Split(':');
                if (int.TryParse(parts[1], out int port))
                {
                    clientBuilder = clientBuilder.WithEndpoint(parts[0], port);
                }
                else
                {
                    clientBuilder = clientBuilder.WithEndpoint(endpoint);
                }
            }
            else
            {
                clientBuilder = clientBuilder.WithEndpoint(endpoint);
            }

            clientBuilder = clientBuilder.WithCredentials(_settings.AccessKey, _settings.SecretKey);

            if (_settings.WithSSL)
            {
                clientBuilder = clientBuilder.WithSSL();
            }

            _minioClient = clientBuilder.Build();
        }

        public async Task EnsureBucketExistsAsync()
        {
            var beArgs = new BucketExistsArgs().WithBucket(_settings.BucketName);
            bool found = await _minioClient.BucketExistsAsync(beArgs);
            if (!found)
            {
                var mbArgs = new MakeBucketArgs().WithBucket(_settings.BucketName);
                await _minioClient.MakeBucketAsync(mbArgs);
            }
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder = "cvs")
        {
            await EnsureBucketExistsAsync();
            var extension = Path.GetExtension(fileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var objectName = string.IsNullOrEmpty(folder) ? uniqueFileName : $"{folder.Trim('/')}/{uniqueFileName}";

            if (fileStream.CanSeek)
            {
                fileStream.Position = 0;
            }

            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                await fileStream.CopyToAsync(ms);
                bytes = ms.ToArray();
            }

            var presignedPutUrl = await _minioClient.PresignedPutObjectAsync(
                new PresignedPutObjectArgs()
                    .WithBucket(_settings.BucketName)
                    .WithObject(objectName)
                    .WithExpiry(300));

            var resolvedContentType = string.IsNullOrEmpty(contentType) ? "application/octet-stream" : contentType;
            using (var http = new HttpClient())
            using (var content = new ByteArrayContent(bytes))
            {
                content.Headers.ContentType = MediaTypeHeaderValue.Parse(resolvedContentType);
                var resp = await http.PutAsync(presignedPutUrl, content);
                resp.EnsureSuccessStatusCode();
            }

            return objectName;
        }

        public async Task<Stream> GetFileStreamAsync(string objectName)
        {
            var presignedUrl = await _minioClient.PresignedGetObjectAsync(
                new PresignedGetObjectArgs()
                    .WithBucket(_settings.BucketName)
                    .WithObject(objectName)
                    .WithExpiry(300));

            using (var http = new HttpClient())
            {
                var bytes = await http.GetByteArrayAsync(presignedUrl);
                return new MemoryStream(bytes);
            }
        }

        public async Task<bool> DeleteFileAsync(string objectName)
        {
            try
            {
                var rmArgs = new RemoveObjectArgs()
                    .WithBucket(_settings.BucketName)
                    .WithObject(objectName);
                await _minioClient.RemoveObjectAsync(rmArgs);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GetPresignedUrlAsync(string objectName, int expiryInSeconds = 3600)
        {
            var presignedArgs = new PresignedGetObjectArgs()
                .WithBucket(_settings.BucketName)
                .WithObject(objectName)
                .WithExpiry(expiryInSeconds);
            return await _minioClient.PresignedGetObjectAsync(presignedArgs);
        }
    }
}
