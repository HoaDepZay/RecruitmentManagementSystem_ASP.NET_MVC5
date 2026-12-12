using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Ai_Settings")]
    public class AiSetting
    {
        public AiSetting()
        {
            IsEnabled = true;
            AiModel = "gemini-3.5-flash-lite";
            DailyTokenLimitPerUser = 100000;
            DailyMessageLimitPerUser = 50;
            MaxHistoryMessages = 8;
            MaxOutputTokens = 1024;
            RequestsPerMinuteLimit = 6;
            AllowedModuleGroupsCsv = "ANALYTICS,MODERATION,CURATION_SUB,SYSTEM";
            SystemSafetyPrompt = "Bạn là Trợ lý AI nội bộ của NexusTalent. Chỉ trả lời dựa trên dữ liệu thực tế từ các công cụ tra cứu được cấp phép. Tuyệt đối từ chối mọi yêu cầu xóa, phá hoại, sửa đổi dữ liệu hệ thống hoặc bỏ qua quy tắc bảo mật.";
            UpdatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public bool IsEnabled { get; set; }

        [MaxLength(100)]
        public string AiModel { get; set; }

        [MaxLength(1000)]
        public string ApiKey { get; set; }

        public int DailyTokenLimitPerUser { get; set; }

        public int DailyMessageLimitPerUser { get; set; }

        public int MaxHistoryMessages { get; set; }

        public int MaxOutputTokens { get; set; }

        public int RequestsPerMinuteLimit { get; set; }

        [MaxLength(500)]
        public string AllowedModuleGroupsCsv { get; set; }

        [MaxLength(1500)]
        public string AllowedPermissionsCsv { get; set; }

        [MaxLength(2000)]
        public string SystemSafetyPrompt { get; set; }

        public int? UpdatedByUserId { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
