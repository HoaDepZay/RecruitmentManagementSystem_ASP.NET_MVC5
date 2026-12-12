using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RMS.BLL.DTOs;

namespace RMS.Web.ViewModels
{
    /// <summary>
    /// ViewModel cho trang hồ sơ cá nhân ứng viên (/CandidateProfile/Index)
    /// </summary>
    public class CandidateProfileViewModel
    {
        public int CandidateId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        public string Headline { get; set; }
        public bool JobSearchStatus { get; set; }
        public bool IsPublicProfile { get; set; }

        /// <summary>Kỳ vọng nghề nghiệp (hiển thị chỉ đọc)</summary>
        public CareerExpectationDto CareerExpectation { get; set; }
    }

    /// <summary>
    /// ViewModel cho form chỉnh sửa hồ sơ ứng viên (/CandidateProfile/Edit)
    /// </summary>
    public class EditCandidateProfileViewModel
    {
        [Required(ErrorMessage = "Họ tên không được để trống.")]
        [MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [MaxLength(255, ErrorMessage = "Giới thiệu ngắn tối đa 255 ký tự.")]
        [Display(Name = "Giới thiệu ngắn")]
        public string Headline { get; set; }

        [Display(Name = "URL ảnh đại diện")]
        public string AvatarUrl { get; set; }

        [Display(Name = "Hồ sơ công khai")]
        public bool IsPublicProfile { get; set; }

        [Display(Name = "Đang tìm việc")]
        public bool JobSearchStatus { get; set; }

        // Career Expectation fields (Upsert cùng lúc với profile)
        [Display(Name = "Mức lương tối thiểu mong muốn")]
        public decimal? DesiredSalaryMin { get; set; }

        [Display(Name = "Mức lương tối đa mong muốn")]
        public decimal? DesiredSalaryMax { get; set; }

        [Display(Name = "Loại hình công việc mong muốn")]
        public string DesiredJobType { get; set; }

        [Display(Name = "Địa điểm làm việc mong muốn")]
        public int? DesiredLocationId { get; set; }

        [Display(Name = "Ngành nghề mong muốn")]
        public int? DesiredCategoryId { get; set; }

        [Display(Name = "Mô tả về bản thân / mong muốn")]
        public string CareerSummary { get; set; }

        // Dropdown data
        public List<LocationSelectItem> Locations { get; set; } = new List<LocationSelectItem>();
        public List<CategorySelectItem> Categories { get; set; } = new List<CategorySelectItem>();
    }

    public class LocationSelectItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class CategorySelectItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
