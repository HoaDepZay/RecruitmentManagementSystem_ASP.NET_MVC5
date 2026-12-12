using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    /// <summary>
    /// Mối quan hệ Follow giữa ứng viên và công ty.
    /// Dùng Composite PK (CandidateId, CompanyId).
    /// Không giới hạn số công ty follow.
    /// </summary>
    [Table("Candidate_FollowedCompanies")]
    public class CandidateFollowedCompany
    {
        public CandidateFollowedCompany()
        {
            FollowedAt = DateTime.Now;
        }

        /// <summary>ID ứng viên đang follow</summary>
        [Key, Column(Order = 0)]
        public int CandidateId { get; set; }

        /// <summary>ID công ty được follow</summary>
        [Key, Column(Order = 1)]
        public int CompanyId { get; set; }

        /// <summary>Thời điểm ứng viên thực hiện follow</summary>
        public DateTime FollowedAt { get; set; }

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
    }
}
