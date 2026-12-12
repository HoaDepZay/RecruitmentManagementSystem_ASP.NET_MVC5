using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    public class CreateJobDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề tuyển dụng.")]
        [StringLength(255, ErrorMessage = "Tiêu đề không được vượt quá 255 ký tự.")]
        public string Title { get; set; }

        public int? LevelId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại hình công việc.")]
        public string JobType { get; set; } = "FULL_TIME"; // 'FULL_TIME', 'PART_TIME', 'REMOTE'

        [Range(1, 999, ErrorMessage = "Số lượng tuyển tối thiểu là 1.")]
        public int Quantity { get; set; } = 1;

        [Required(ErrorMessage = "Vui lòng chọn hạn nộp hồ sơ.")]
        public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);

        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public bool IsSalaryAgreement { get; set; } = false;

        [Required(ErrorMessage = "Vui lòng nhập mô tả công việc.")]
        public string JobDescription { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập yêu cầu ứng viên.")]
        public string Requirements { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập quyền lợi ứng viên.")]
        public string Benefits { get; set; }

        public List<int> CategoryIds { get; set; } = new List<int>();
        public List<int> SubCategoryIds { get; set; } = new List<int>();
        public string CustomCategoryName { get; set; }

        public List<int> LocationIds { get; set; } = new List<int>();
        public string WorkProvince { get; set; }
        public string WorkWard { get; set; }

        public string EducationLevel { get; set; }
        public string ExperienceRequired { get; set; }
    }

    public class UpdateJobDto : CreateJobDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class JobDetailDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyWebsite { get; set; }
        public string CompanySize { get; set; }
        public string CompanyIndustry { get; set; }

        public string Title { get; set; }
        public int? LevelId { get; set; }
        public string LevelName { get; set; }
        public string JobType { get; set; }
        public int Quantity { get; set; }
        public DateTime Deadline { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public bool IsSalaryAgreement { get; set; }
        public string JobDescription { get; set; }
        public string Requirements { get; set; }
        public string Benefits { get; set; }
        public string Status { get; set; }
        public string EducationLevel { get; set; }
        public string ExperienceRequired { get; set; }
        public string WorkProvince { get; set; }
        public string WorkWard { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<string> Categories { get; set; } = new List<string>();
        public List<int> CategoryIds { get; set; } = new List<int>();
        public List<string> SubCategories { get; set; } = new List<string>();
        public List<int> SubCategoryIds { get; set; } = new List<int>();
        public List<string> Locations { get; set; } = new List<string>();
        public List<int> LocationIds { get; set; } = new List<int>();

        public int TotalApplicants { get; set; }
        public bool IsSaved { get; set; }
        public bool HasApplied { get; set; }
        public string ApplicationStatus { get; set; }
    }

    public class EmployerJobItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string LevelName { get; set; }
        public string JobType { get; set; }
        public DateTime Deadline { get; set; }
        public string Status { get; set; } // 'PUBLISHED', 'CLOSED', 'EXPIRED'
        public DateTime CreatedAt { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public bool IsSalaryAgreement { get; set; }

        public int TotalApplicants { get; set; }
        public int PendingCount { get; set; }
        public int ViewedCount { get; set; }
        public int InterviewCount { get; set; }
        public int RejectedCount { get; set; }

        public List<string> Categories { get; set; } = new List<string>();
        public List<string> Locations { get; set; } = new List<string>();
    }

    public class JobFilterDto
    {
        public string Keyword { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public List<int> SubCategoryIds { get; set; } = new List<int>();
        public int? LocationId { get; set; }
        public int? LevelId { get; set; }
        public string JobType { get; set; }
        public decimal? SalaryMin { get; set; }
        public string SortBy { get; set; } = "priority";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
    }
}
