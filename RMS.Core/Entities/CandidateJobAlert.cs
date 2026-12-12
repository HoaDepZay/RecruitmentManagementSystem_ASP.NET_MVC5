using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    /// <summary>
    /// Bộ tiêu chí thông báo việc làm tự động của ứng viên.
    /// Mỗi ứng viên tối đa 5 alerts đang hoạt động (kiểm tra tại BLL).
    /// </summary>
    [Table("Candidate_JobAlerts")]
    public class CandidateJobAlert
    {
        public CandidateJobAlert()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>ID ứng viên sở hữu alert này</summary>
        public int CandidateId { get; set; }

        /// <summary>Tên alert do ứng viên đặt (tối đa 100 ký tự)</summary>
        [Required]
        [MaxLength(100)]
        public string AlertName { get; set; }

        /// <summary>Từ khóa tìm kiếm (match với Job.Title và Job.JobDescription)</summary>
        [MaxLength(255)]
        public string Keywords { get; set; }

        /// <summary>Lọc theo ngành nghề (tùy chọn)</summary>
        public int? CategoryId { get; set; }

        /// <summary>Lọc theo chuyên môn con (Sub-category, tùy chọn)</summary>
        public int? SubCategoryId { get; set; }

        /// <summary>Lọc theo địa điểm (tùy chọn)</summary>
        public int? LocationId { get; set; }

        /// <summary>Mức lương tối thiểu mong muốn (tùy chọn)</summary>
        public decimal? SalaryMin { get; set; }

        /// <summary>Mức lương tối đa mong muốn (tùy chọn)</summary>
        public decimal? SalaryMax { get; set; }

        /// <summary>Loại hình công việc: 'FULL_TIME', 'PART_TIME', 'REMOTE' (tùy chọn)</summary>
        [MaxLength(50)]
        public string JobType { get; set; }

        /// <summary>Trạng thái bật/tắt của alert</summary>
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("SubCategoryId")]
        public virtual SubCategory SubCategory { get; set; }

        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }
    }
}
