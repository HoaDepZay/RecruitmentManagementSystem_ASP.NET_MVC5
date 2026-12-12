using System;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    // ================================================================
    // DTOs cho Job Alerts (UC-C05: Thông báo việc làm tự động)
    // ================================================================

    /// <summary>DTO tạo mới Job Alert</summary>
    public class CreateJobAlertDto
    {
        [Required(ErrorMessage = "Tên alert không được để trống.")]
        [MaxLength(100, ErrorMessage = "Tên alert tối đa 100 ký tự.")]
        public string AlertName { get; set; }

        [MaxLength(255, ErrorMessage = "Từ khóa tối đa 255 ký tự.")]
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
        public string JobType { get; set; }
    }

    /// <summary>DTO hiển thị thông tin Job Alert</summary>
    public class JobAlertDto
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public string AlertName { get; set; }
        public string Keywords { get; set; }

        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        public int? SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }

        public int? LocationId { get; set; }
        public string LocationName { get; set; }

        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string JobType { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
