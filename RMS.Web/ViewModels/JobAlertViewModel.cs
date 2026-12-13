using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RMS.BLL.DTOs;

namespace RMS.Web.ViewModels
{
    public class FollowedCompanyNoticeItem
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string LogoUrl { get; set; }
        public string Address { get; set; }
        public int ActiveJobCount { get; set; }
        public DateTime FollowedAt { get; set; }
    }

    public class NotificationFeedItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// ViewModel cho trang quản lý Thông báo Việc làm & Theo dõi Công ty (/JobAlert/Index)
    /// </summary>
    public class JobAlertIndexViewModel
    {
        /// <summary>Danh sách tất cả alerts của ứng viên</summary>
        public List<JobAlertDto> Alerts { get; set; } = new List<JobAlertDto>();

        /// <summary>Số alerts đang active (để hiển thị giới hạn 5/5)</summary>
        public int ActiveAlertCount { get; set; }

        /// <summary>Giới hạn tối đa (5)</summary>
        public int MaxAlerts { get; set; } = 5;

        public bool CanCreateMore => ActiveAlertCount < MaxAlerts;

        public string ActiveTab { get; set; } = "alerts";
        public List<FollowedCompanyNoticeItem> FollowedCompanies { get; set; } = new List<FollowedCompanyNoticeItem>();
        public List<NotificationFeedItem> FollowNotifications { get; set; } = new List<NotificationFeedItem>();
        public List<NotificationFeedItem> AlertNotifications { get; set; } = new List<NotificationFeedItem>();
    }

    /// <summary>
    /// ViewModel cho form tạo mới Job Alert (/JobAlert/Create)
    /// </summary>
    public class CreateJobAlertViewModel
    {
        [Required(ErrorMessage = "Tên alert không được để trống.")]
        [MaxLength(100, ErrorMessage = "Tên alert tối đa 100 ký tự.")]
        [Display(Name = "Tên alert")]
        public string AlertName { get; set; }

        [MaxLength(255, ErrorMessage = "Từ khóa tối đa 255 ký tự.")]
        [Display(Name = "Từ khóa tìm kiếm")]
        public string Keywords { get; set; }

        [Display(Name = "Ngành nghề")]
        public int? CategoryId { get; set; }

        [Display(Name = "Chuyên môn (Sub-category)")]
        public int? SubCategoryId { get; set; }

        [Display(Name = "Địa điểm")]
        public int? LocationId { get; set; }

        [Display(Name = "Lương tối thiểu (VND)")]
        public decimal? SalaryMin { get; set; }

        [Display(Name = "Lương tối đa (VND)")]
        public decimal? SalaryMax { get; set; }

        [Display(Name = "Loại hình công việc")]
        public string JobType { get; set; }

        // Dropdown data
        public List<CategorySelectItem> Categories { get; set; } = new List<CategorySelectItem>();
        public List<RMS.Core.Entities.SubCategory> SubCategories { get; set; } = new List<RMS.Core.Entities.SubCategory>();
        public List<LocationSelectItem> Locations { get; set; } = new List<LocationSelectItem>();
    }

    /// <summary>ViewModel danh sách việc làm hiện khớp với một Job Alert.</summary>
    public class JobAlertMatchesViewModel
    {
        public JobAlertDto Alert { get; set; }
        public List<JobDetailDto> Jobs { get; set; } = new List<JobDetailDto>();
    }
}
