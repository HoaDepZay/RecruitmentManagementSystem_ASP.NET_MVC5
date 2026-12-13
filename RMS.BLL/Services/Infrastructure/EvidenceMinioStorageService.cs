using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public class EvidenceMinioSettings : MinioSettings
    {
    }

    public interface IEvidenceStorageService
    {
        Task<string> UploadEvidenceAsync(Stream fileStream, string fileName, string contentType);
        Task<Stream> GetEvidenceStreamAsync(string objectName);
    }

    public class EvidenceMinioStorageService : IEvidenceStorageService
    {
        private readonly IMinioClient _minioClient;
        private readonly EvidenceMinioSettings _settings;

        public EvidenceMinioStorageService() : this(Microsoft.Extensions.Options.Options.Create(new EvidenceMinioSettings
        {
            Endpoint = AppConfigHelper.Get("EvidenceMinio:Endpoint", AppConfigHelper.Get("MinioSettings:Endpoint", "100.109.65.2:9000")),
            AccessKey = AppConfigHelper.Get("EvidenceMinio:AccessKey", AppConfigHelper.Get("MinioSettings:AccessKey", "")),
            SecretKey = AppConfigHelper.Get("EvidenceMinio:SecretKey", AppConfigHelper.Get("MinioSettings:SecretKey", "")),
            BucketName = AppConfigHelper.Get("EvidenceMinio:BucketName", AppConfigHelper.Get("MinioSettings:BucketName", "recruitment-management-system")),
            WithSSL = bool.TryParse(AppConfigHelper.Get("EvidenceMinio:WithSSL", "false"), out var ssl) && ssl
        })) { }

        public EvidenceMinioStorageService(IOptions<EvidenceMinioSettings> settings)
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

        private async Task EnsureBucketExistsAsync()
        {
            var beArgs = new BucketExistsArgs().WithBucket(_settings.BucketName);
            bool found = await _minioClient.BucketExistsAsync(beArgs);
            if (!found)
            {
                var mbArgs = new MakeBucketArgs().WithBucket(_settings.BucketName);
                await _minioClient.MakeBucketAsync(mbArgs);
            }
        }

        public async Task<string> UploadEvidenceAsync(Stream fileStream, string fileName, string contentType)
        {
            await EnsureBucketExistsAsync();
            var extension = Path.GetExtension(fileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var objectName = $"evidences/{DateTime.Now:yyyyMM}/{uniqueFileName}";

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

        public async Task<Stream> GetEvidenceStreamAsync(string objectName)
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
    }
}
