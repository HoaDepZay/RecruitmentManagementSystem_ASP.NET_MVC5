using System.Collections.Generic;
using RMS.Core.Entities;
using RMS.Web.ViewComponents;

namespace RMS.Web.ViewModels
{
    /// <summary>
    /// Strongly-typed Props cho trang chủ Client theo phong cách TopCV.
    /// </summary>
    public class HomePageViewModel
    {
        public int TotalActiveJobs { get; set; }
        public int TotalApprovedCompanies { get; set; }

        public List<CategorySummaryItem> Categories { get; set; } = new List<CategorySummaryItem>();
        public List<Location> Locations { get; set; } = new List<Location>();

        /// <summary>Danh sách việc làm tốt nhất (hỗ trợ lọc nhanh theo địa điểm/mức lương/ngẫu nhiên).</summary>
        public List<JobCardModel> BestJobs { get; set; } = new List<JobCardModel>();

        /// <summary>Danh sách việc làm hấp dẫn hiển thị cùng cột banner dọc.</summary>
        public List<JobCardModel> AttractiveJobs { get; set; } = new List<JobCardModel>();

        /// <summary>Các thương hiệu lớn tiêu biểu (VN & Quốc tế).</summary>
        public List<CompanyCardModel> TopCompanies { get; set; } = new List<CompanyCardModel>();

        /// <summary>Danh sách ngành nghề cho tab lọc Thương hiệu lớn.</summary>
        public List<string> CompanyIndustries { get; set; } = new List<string>();

        /// <summary>Danh sách logo đối tác nổi bật (dải logo cuối trang).</summary>
        public List<CompanyCardModel> SpotlightLogos { get; set; } = new List<CompanyCardModel>();
    }

    public class CategorySummaryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int JobCount { get; set; }
        public string IconName { get; set; } = "briefcase";
        public string AccentColor { get; set; } = "emerald";

        /// <summary>Các nhóm chuyên môn con hiển thị khi hover vào sidebar danh mục.</summary>
        public List<CategorySubItem> SubItems { get; set; } = new List<CategorySubItem>();

        /// <summary>Top tin tuyển dụng thực tế thuộc ngành này để hiển thị trong flyout mega-menu.</summary>
        public List<JobCardModel> FeaturedJobs { get; set; } = new List<JobCardModel>();
    }

    public class CategorySubItem
    {
        public string Label { get; set; }
        public string QueryKeyword { get; set; }
    }
}
