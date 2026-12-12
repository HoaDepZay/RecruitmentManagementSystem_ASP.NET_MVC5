using System;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    // ================================================================
    // DTOs cho Company Review (UC-C06: Đánh giá Công ty)
    // ================================================================

    /// <summary>DTO tạo mới đánh giá công ty</summary>
    public class CreateCompanyReviewDto
    {
        [Required(ErrorMessage = "Vui lòng chọn công ty cần đánh giá.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn số sao đánh giá.")]
        [Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao.")]
        public byte Rating { get; set; }

        [MaxLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự.")]
        public string Title { get; set; }

        public string Content { get; set; }

        /// <summary>Đánh giá ẩn danh: true = không hiển thị tên ứng viên</summary>
        public bool IsAnonymous { get; set; }
    }

    /// <summary>DTO cập nhật đánh giá công ty</summary>
    public class UpdateCompanyReviewDto
    {
        [Required(ErrorMessage = "Vui lòng chọn số sao đánh giá.")]
        [Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao.")]
        public byte Rating { get; set; }

        [MaxLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự.")]
        public string Title { get; set; }

        public string Content { get; set; }

        public bool IsAnonymous { get; set; }
    }

    /// <summary>DTO hiển thị thông tin đánh giá công ty</summary>
    public class CompanyReviewDto
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }

        /// <summary>Tên ứng viên (null nếu IsAnonymous = true)</summary>
        public string CandidateName { get; set; }

        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        public byte Rating { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsAnonymous { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>DTO thống kê đánh giá của một công ty</summary>
    public class CompanyRatingSummaryDto
    {
        public int CompanyId { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int FiveStars { get; set; }
        public int FourStars { get; set; }
        public int ThreeStars { get; set; }
        public int TwoStars { get; set; }
        public int OneStar { get; set; }
    }
}
