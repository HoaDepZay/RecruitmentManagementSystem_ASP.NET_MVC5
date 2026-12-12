using System;
using System.Configuration;
using System.IO;

namespace RMS.BLL.Helpers
{
    public class MinioHelper
    {
        // Trong th?c t? s? dùng Minio.NET package.
        // Demo c?u trúc Helper.
        
        public static string UploadCV(Stream fileStream, string fileName)
        {
            // var endpoint = ConfigurationManager.AppSettings["MINIO_ENDPOINT"];
            // var accessKey = ConfigurationManager.AppSettings["MINIO_ACCESS_KEY"];
            // var secretKey = ConfigurationManager.AppSettings["MINIO_SECRET_KEY"];
            // var bucketName = ConfigurationManager.AppSettings["MINIO_BUCKET_NAME"];
            
            // Logic upload to MinIO...
            
            return $"https://cdn.danghoa-erp.site/media/cvs/{Guid.NewGuid()}_{fileName}";
        }
    }
}
