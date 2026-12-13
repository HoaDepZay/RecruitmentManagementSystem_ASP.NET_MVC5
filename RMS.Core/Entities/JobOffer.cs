using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Job_Offers")]
    public class JobOffer
    {
        public JobOffer()
        {
            SalaryType = "GROSS";
            WorkingDaysPerWeek = 5;
            Status = "PENDING";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ApplicationId { get; set; }
        public int CompanyId { get; set; }
        public int CreatedByUserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string SalaryText { get; set; }

        [Required]
        [MaxLength(20)]
        public string SalaryType { get; set; } // 'GROSS' | 'NET'

        public int WorkingDaysPerWeek { get; set; } // 1..7

        [MaxLength(100)]
        public string? WorkingHours { get; set; }

        [Required]
        [MaxLength(50)]
        public string WorkMode { get; set; } // 'ONSITE' | 'REMOTE' | 'HYBRID'

        [MaxLength(500)]
        public string? WorkLocation { get; set; }

        [Required]
        [MaxLength(200)]
        public string Department { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmploymentType { get; set; } // 'OFFICIAL' | 'PROBATION' | 'INTERN' | 'PART_TIME'

        [MaxLength(100)]
        public string? ProbationDuration { get; set; } // Null if OFFICIAL

        [MaxLength(100)]
        public string? ContractDuration { get; set; } // Nullable

        [MaxLength(150)]
        public string? ReportingManager { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? ExpiresAt { get; set; }

        public string? Benefits { get; set; }
        public string? AdditionalNote { get; set; }

        [MaxLength(500)]
        public string? AttachmentUrl { get; set; }

        [MaxLength(255)]
        public string? AttachmentName { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } // 'PENDING' | 'ACCEPTED' | 'REJECTED'

        public string? CandidateResponseNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
