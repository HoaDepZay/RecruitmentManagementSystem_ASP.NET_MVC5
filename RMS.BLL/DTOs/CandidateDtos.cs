using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    // ================================================================
    // DTOs cho Candidate Profile (UC-C08: Public Profile)
    // ================================================================

    /// <summary>DTO cập nhật thông tin hồ sơ cơ bản của ứng viên</summary>
    public class UpdateCandidateDto
    {
        [Required(ErrorMessage = "Họ tên không được để trống.")]
        [MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        public string FullName { get; set; }

        [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
        public string Phone { get; set; }

        [MaxLength(255, ErrorMessage = "Giới thiệu ngắn tối đa 255 ký tự.")]
        public string Headline { get; set; }

        /// <summary>URL ảnh đại diện (sau khi upload lên MinIO)</summary>
        [MaxLength(500)]
        public string AvatarUrl { get; set; }

        /// <summary>Bật/tắt chế độ hồ sơ công khai</summary>
        public bool IsPublicProfile { get; set; }

        /// <summary>Bật/tắt trạng thái đang tìm việc</summary>
        public bool JobSearchStatus { get; set; }
    }

    /// <summary>DTO tìm kiếm ứng viên có hồ sơ công khai (dành cho NTD)</summary>
    public class CandidateSearchDto
    {
        /// <summary>Từ khóa tìm kiếm (FullName, Headline, Skills)</summary>
        public string Keywords { get; set; }

        /// <summary>Lọc theo kỹ năng cụ thể</summary>
        public string Skill { get; set; }

        /// <summary>Lọc theo kỳ vọng địa điểm</summary>
        public int? DesiredLocationId { get; set; }

        /// <summary>Lọc theo kỳ vọng ngành nghề</summary>
        public int? DesiredCategoryId { get; set; }

        /// <summary>Lọc theo loại hình công việc mong muốn</summary>
        public string DesiredJobType { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    /// <summary>DTO thông tin đầy đủ hồ sơ ứng viên (dùng trong trang Profile cá nhân)</summary>
    public class CandidateProfileDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string AvatarUrl { get; set; }
        public string Headline { get; set; }
        public bool JobSearchStatus { get; set; }
        public bool IsPublicProfile { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>Kỳ vọng nghề nghiệp (nếu có)</summary>
        public CareerExpectationDto CareerExpectation { get; set; }
    }

    /// <summary>DTO hồ sơ công khai của ứng viên (hiển thị cho NTD)</summary>
    public class PublicCandidateDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string AvatarUrl { get; set; }
        public string Headline { get; set; }
        public bool JobSearchStatus { get; set; }

        /// <summary>Danh sách kỹ năng</summary>
        public List<string> Skills { get; set; } = new List<string>();

        /// <summary>Tóm tắt kinh nghiệm làm việc gần nhất</summary>
        public string LatestExperience { get; set; }

        /// <summary>Tóm tắt học vấn gần nhất</summary>
        public string LatestEducation { get; set; }

        /// <summary>Kỳ vọng nghề nghiệp (nếu có và hồ sơ public)</summary>
        public CareerExpectationDto CareerExpectation { get; set; }
    }
}
