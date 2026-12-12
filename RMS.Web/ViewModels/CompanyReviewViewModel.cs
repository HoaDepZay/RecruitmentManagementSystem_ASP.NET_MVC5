using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RMS.BLL.DTOs;

namespace RMS.Web.ViewModels
{
    /// <summary>
    /// ViewModel cho form tạo / sửa đánh giá công ty
    /// </summary>
    public class CompanyReviewViewModel
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogoUrl { get; set; }

        /// <summary>ID review nếu đang chỉnh sửa (null = tạo mới)</summary>
        public int? ReviewId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn số sao đánh giá.")]
        [Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao.")]
        [Display(Name = "Đánh giá")]
        public byte Rating { get; set; }

        [MaxLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự.")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; }

        [Display(Name = "Nội dung đánh giá")]
        public string Content { get; set; }

        [Display(Name = "Đánh giá ẩn danh")]
        public bool IsAnonymous { get; set; }

        public bool IsEditing => ReviewId.HasValue;
    }

    /// <summary>
    /// ViewModel cho phần hiển thị danh sách reviews trên trang công ty
    /// </summary>
    public class CompanyReviewListViewModel
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        /// <summary>Thông tin tổng hợp đánh giá</summary>
        public CompanyRatingSummaryDto RatingSummary { get; set; }

        /// <summary>Danh sách reviews hiển thị</summary>
        public List<CompanyReviewDto> Reviews { get; set; } = new List<CompanyReviewDto>();

        /// <summary>Đánh giá hiện tại của ứng viên đang đăng nhập (nếu có)</summary>
        public CompanyReviewDto CurrentUserReview { get; set; }

        /// <summary>Ứng viên có đủ điều kiện review (đã ứng tuyển vào công ty)</summary>
        public bool CanReview { get; set; }
    }
}
