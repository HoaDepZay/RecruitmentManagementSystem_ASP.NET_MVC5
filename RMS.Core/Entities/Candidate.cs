using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Candidates")]
    public class Candidate
    {
        public Candidate()
        {
            JobSearchStatus = true;
            IsDeleted = false;
            IsPublicProfile = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            CandidateCvs = new HashSet<CandidateCv>();
            CandidateSkills = new HashSet<CandidateSkill>();
            CandidateExperiences = new HashSet<CandidateExperience>();
            CandidateEducations = new HashSet<CandidateEducation>();
            SavedJobs = new HashSet<SavedJob>();
            Applications = new HashSet<Application>();
            // Candidate-Centric collections
            CandidateJobAlerts = new HashSet<CandidateJobAlert>();
            CompanyReviews = new HashSet<CompanyReview>();
            FollowedCompanies = new HashSet<CandidateFollowedCompany>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        /// <summary>URL ảnh đại diện ứng viên (từ MinIO storage)</summary>
        [MaxLength(500)]
        public string AvatarUrl { get; set; }

        /// <summary>Giới thiệu ngắn / tagline của ứng viên (tối đa 255 ký tự)</summary>
        [MaxLength(255)]
        public string Headline { get; set; }

        /// <summary>Trạng thái đang tìm việc (true = đang tìm việc)</summary>
        public bool JobSearchStatus { get; set; }

        /// <summary>Hồ sơ công khai: true = NTD có thể tìm kiếm ứng viên này</summary>
        public bool IsPublicProfile { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Collections hiện có
        public virtual ICollection<CandidateCv> CandidateCvs { get; set; }
        public virtual ICollection<CandidateSkill> CandidateSkills { get; set; }
        public virtual ICollection<CandidateExperience> CandidateExperiences { get; set; }
        public virtual ICollection<CandidateEducation> CandidateEducations { get; set; }
        public virtual ICollection<SavedJob> SavedJobs { get; set; }
        public virtual ICollection<Application> Applications { get; set; }

        // Collections Candidate-Centric mới
        public virtual ICollection<CandidateJobAlert> CandidateJobAlerts { get; set; }
        public virtual ICollection<CompanyReview> CompanyReviews { get; set; }
        public virtual ICollection<CandidateFollowedCompany> FollowedCompanies { get; set; }
    }
}
