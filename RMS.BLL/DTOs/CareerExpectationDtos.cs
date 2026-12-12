using System;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    // ================================================================
    // DTOs cho Career Expectation (UC-C09: Kỳ vọng nghề nghiệp)
    // ================================================================

    /// <summary>DTO tạo mới hoặc cập nhật kỳ vọng nghề nghiệp (Upsert)</summary>
    public class UpsertCareerExpectationDto
    {
        /// <summary>Mức lương tối thiểu mong muốn</summary>
        public decimal? DesiredSalaryMin { get; set; }

        /// <summary>Mức lương tối đa mong muốn</summary>
        public decimal? DesiredSalaryMax { get; set; }

        /// <summary>Loại hình công việc mong muốn: 'FULL_TIME', 'PART_TIME', 'REMOTE', 'ANY'</summary>
        public string DesiredJobType { get; set; }

        /// <summary>Địa điểm làm việc mong muốn</summary>
        public int? DesiredLocationId { get; set; }

        /// <summary>Ngành nghề mong muốn</summary>
        public int? DesiredCategoryId { get; set; }

        /// <summary>Chuyên môn con (Sub-category) mong muốn</summary>
        public int? DesiredSubCategoryId { get; set; }

        /// <summary>Mô tả ngắn về bản thân / mong muốn nghề nghiệp</summary>
        public string Summary { get; set; }
    }

    /// <summary>DTO hiển thị thông tin kỳ vọng nghề nghiệp</summary>
    public class CareerExpectationDto
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }

        public decimal? DesiredSalaryMin { get; set; }
        public decimal? DesiredSalaryMax { get; set; }

        public string DesiredJobType { get; set; }

        public int? DesiredLocationId { get; set; }
        public string DesiredLocationName { get; set; }

        public int? DesiredCategoryId { get; set; }
        public string DesiredCategoryName { get; set; }

        public int? DesiredSubCategoryId { get; set; }
        public string DesiredSubCategoryName { get; set; }

        public string Summary { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
