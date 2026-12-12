using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Trust_Safety_Settings")]
    public class TrustSafetySetting
    {
        public TrustSafetySetting()
        {
            MinIndependentReports = 3;
            MinTrustWeightScore = 7;
            WindowHours = 48;
            MinHighRiskEvidenceReports = 2;
            ApplyEligibilityDays = 7;
            AlertApplicantsDays = 7;
            MaxReportsPerDay = 5;
            AutoQuarantineEnabled = true;
            HighRiskKeywords = "đặt cọc,phí giữ chỗ,phí hồ sơ,phí đồng phục,chuyển khoản,telegram,việc nhẹ lương cao,hoa hồng hệ thống,nạp tiền,đa cấp,cọc tiền";
            UpdatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MinIndependentReports { get; set; }

        public int MinTrustWeightScore { get; set; }

        public int WindowHours { get; set; }

        public int MinHighRiskEvidenceReports { get; set; }

        public int ApplyEligibilityDays { get; set; }

        public int AlertApplicantsDays { get; set; }

        public int MaxReportsPerDay { get; set; }

        public bool AutoQuarantineEnabled { get; set; }

        [MaxLength(2000)]
        public string? HighRiskKeywords { get; set; }

        public int? UpdatedByUserId { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
