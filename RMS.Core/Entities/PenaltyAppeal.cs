using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Penalty_Appeals")]
    public class PenaltyAppeal
    {
        public PenaltyAppeal()
        {
            Status = "PENDING";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(20)]
        public string TargetType { get; set; } // 'JOB' | 'COMPANY'

        public int TargetId { get; set; }

        public int SubmittedByUserId { get; set; }

        [Required]
        public string Reason { get; set; }

        public string? EvidenceNote { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } // 'PENDING' | 'APPROVED' | 'REJECTED'

        public string? AdminNote { get; set; }

        public int? ReviewedByUserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }
    }
}
