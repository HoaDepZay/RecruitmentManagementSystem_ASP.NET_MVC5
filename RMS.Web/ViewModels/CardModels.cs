using System;
using System.Collections.Generic;
using RMS.Core.Entities;

namespace RMS.Web.ViewComponents
{
    public class JobCardModel
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string LocationName { get; set; }
        public string LocationCode { get; set; }
        public List<int> LocationIds { get; set; } = new List<int>();
        public List<int> CategoryIds { get; set; } = new List<int>();
        public string SalaryText { get; set; }
        public decimal? SalaryMax { get; set; }
        public string JobType { get; set; }
        public string LevelName { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsSaved { get; set; }
        public bool IsHot { get; set; }
        public string BadgeText { get; set; }
        public string BadgeColor { get; set; }
        /// <summary>"compact" (dùng cho Grid 2-3 cột trên Home) hoặc "detailed" (dùng cho danh sách tìm việc).</summary>
        public string Variant { get; set; } = "detailed";
    }

    public class CompanyCardModel
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string LogoUrl { get; set; }
        public string Address { get; set; }
        public string Industry { get; set; }
        public string CompanySize { get; set; }
        public int ActiveJobsCount { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public bool IsVerified { get; set; } = true;
        public string BadgeText { get; set; }
        public string BadgeColor { get; set; }
    }

    public class EmployerJobFormModel
    {
        public bool IsEdit { get; set; }
        public int Id { get; set; }
        public string Title { get; set; }
        public int? LevelId { get; set; }
        public string JobType { get; set; } = "FULL_TIME";
        public int Quantity { get; set; } = 1;
        public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public bool IsSalaryAgreement { get; set; }
        public string JobDescription { get; set; }
        public string Requirements { get; set; }
        public string Benefits { get; set; }
        public string EducationLevel { get; set; }
        public string ExperienceRequired { get; set; }
        public string WorkProvince { get; set; }
        public string WorkWard { get; set; }
        public string CustomCategoryName { get; set; }
        public List<int> CategoryIds { get; set; } = new List<int>();
        public List<int> SubCategoryIds { get; set; } = new List<int>();
        public List<int> LocationIds { get; set; } = new List<int>();

        public List<Category> Categories { get; set; } = new List<Category>();
        public List<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
        public List<Location> Locations { get; set; } = new List<Location>();
        public List<Level> Levels { get; set; } = new List<Level>();
    }

    public class GoogleAuthButtonModel
    {
        public string Label { get; set; } = "Tiếp tục với Google";
        public string ReturnUrl { get; set; }
        public bool Compact { get; set; } = false;
    }

    public class SearchBannerModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Keyword { get; set; } = "";
        public int? SelectedLocationId { get; set; }
        public int? SelectedCategoryId { get; set; }
        public bool Compact { get; set; } = false;
        public List<Location> Locations { get; set; } = new List<Location>();
        public List<Category> Categories { get; set; } = new List<Category>();
    }

    public class SectionHeaderModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string BadgeText { get; set; }
        public string BadgeTone { get; set; } = "emerald";
        public string ViewAllUrl { get; set; } = "/Job";
        public string ViewAllLabel { get; set; } = "Xem tất cả";
    }
}
