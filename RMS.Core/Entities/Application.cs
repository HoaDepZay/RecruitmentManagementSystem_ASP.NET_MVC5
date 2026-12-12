using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Applications")]
    public class Application
    {
        public Application()
        {
            Status = "PENDING";
            IsDeleted = false;
            AppliedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            ApplicationHistories = new HashSet<ApplicationHistory>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int JobId { get; set; }

        public int CandidateId { get; set; }

        public int CvId { get; set; }

        public string CoverLetter { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } // 'PENDING', 'VIEWED', 'INTERVIEW', 'REJECTED'

        [MaxLength(500)]
        public string EmployerNote { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime AppliedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("CvId")]
        public virtual CandidateCv CandidateCv { get; set; }

        public virtual ICollection<ApplicationHistory> ApplicationHistories { get; set; }
    }
}
