namespace RMS.BLL.DTOs
{
    public class MinioSettings
    {
        public string Endpoint { get; set; } = "100.109.65.2:9000";
        public string AccessKey { get; set; } = "";
        public string SecretKey { get; set; } = "31052006";
        public string BucketName { get; set; } = "rms";
        public bool WithSSL { get; set; } = false;
    }
}
