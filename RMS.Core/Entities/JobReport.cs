using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Job_Reports")]
    public class JobReport
    {
        public JobReport()
        {
            TargetType = "JOB";
            Status = "PENDING";
            TrustWeight = 1;
            IsHighRisk = false;
            CreatedAt = DateTime.Now;
            Evidences = new HashSet<ReportEvidence>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int? JobId { get; set; }

        [Required]
        [MaxLength(20)]
        public string TargetType { get; set; } // 'JOB', 'COMPANY'

        public int? CompanyId { get; set; }

        public int? ReporterUserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ReporterEmail { get; set; }

        [MaxLength(255)]
        public string ReporterName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Reason { get; set; } // 'SCAM_FEES', 'MLM', 'FAKE_IDENTITY', 'BAIT_AND_SWITCH', 'DATA_HARVEST', 'INACCURATE', 'INAPPROPRIATE', 'EXPIRED', 'OTHER'

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; }

        [MaxLength(255)]
        public string? SuspectContact { get; set; }

        public int TrustWeight { get; set; }

        public bool IsHighRisk { get; set; }

        [MaxLength(500)]
        public string? MatchedKeywords { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } // 'PENDING', 'RESOLVED', 'DISMISSED'

        [MaxLength(1000)]
        public string? AdminNote { get; set; }

        public int? ReviewedByUserId { get; set; }

        [MaxLength(50)]
        public string? ActionTaken { get; set; } // 'NONE', 'BLOCK_JOB', 'BLOCK_COMPANY_BLACKLIST', 'DISMISSED'

        public DateTime CreatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("ReporterUserId")]
        public virtual User ReporterUser { get; set; }

        public virtual ICollection<ReportEvidence> Evidences { get; set; }
    }
}
