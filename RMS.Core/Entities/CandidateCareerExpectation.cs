using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    /// <summary>
    /// Kỳ vọng nghề nghiệp của ứng viên.
    /// Mỗi ứng viên có tối đa 1 bản ghi (UNIQUE CandidateId).
    /// Dùng Upsert khi cập nhật.
    /// </summary>
    [Table("Candidate_CareerExpectations")]
    public class CandidateCareerExpectation
    {
        public CandidateCareerExpectation()
        {
            UpdatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>ID ứng viên (UNIQUE - mỗi ứng viên 1 bản ghi)</summary>
        public int CandidateId { get; set; }

        /// <summary>Mức lương tối thiểu mong muốn</summary>
        public decimal? DesiredSalaryMin { get; set; }

        /// <summary>Mức lương tối đa mong muốn</summary>
        public decimal? DesiredSalaryMax { get; set; }

        /// <summary>Loại hình công việc mong muốn: 'FULL_TIME', 'PART_TIME', 'REMOTE', 'ANY'</summary>
        [MaxLength(50)]
        public string DesiredJobType { get; set; }

        /// <summary>Địa điểm làm việc mong muốn</summary>
        public int? DesiredLocationId { get; set; }

        /// <summary>Tỉnh/Thành phố (Bộ địa chỉ mới VN)</summary>
        [MaxLength(150)]
        public string DesiredProvince { get; set; }

        /// <summary>Phường/Xã (Bộ địa chỉ mới VN)</summary>
        [MaxLength(150)]
        public string DesiredWard { get; set; }

        /// <summary>Ngành nghề mong muốn</summary>
        public int? DesiredCategoryId { get; set; }

        /// <summary>Chuyên môn con (Sub-category) mong muốn</summary>
        public int? DesiredSubCategoryId { get; set; }

        /// <summary>Mô tả ngắn về bản thân / mong muốn nghề nghiệp</summary>
        public string Summary { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("DesiredLocationId")]
        public virtual Location DesiredLocation { get; set; }

        [ForeignKey("DesiredCategoryId")]
        public virtual Category DesiredCategory { get; set; }

        [ForeignKey("DesiredSubCategoryId")]
        public virtual SubCategory DesiredSubCategory { get; set; }
    }
}
