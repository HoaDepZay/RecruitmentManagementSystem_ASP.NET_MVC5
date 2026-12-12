using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý đánh giá công ty bởi ứng viên.
    /// Xử lý nghiệp vụ UC-C06.
    /// </summary>
    public interface ICompanyReviewService
    {
        /// <summary>Lấy danh sách đánh giá của một công ty (chỉ lấy Status = 'VISIBLE')</summary>
        Task<List<CompanyReviewDto>> GetReviewsForCompanyAsync(int companyId);

        /// <summary>Lấy thông tin đánh giá mà ứng viên đã viết cho một công ty (nếu có)</summary>
        Task<CompanyReviewDto> GetCandidateReviewForCompanyAsync(int candidateId, int companyId);

        /// <summary>
        /// Tạo mới đánh giá công ty.
        /// Validate: ứng viên phải có Application vào company (BR-C06),
        /// chưa review công ty này (BR-C07).
        /// </summary>
        Task<ServiceResultDto> CreateReviewAsync(int candidateId, CreateCompanyReviewDto dto);

        /// <summary>
        /// Cập nhật đánh giá đã có.
        /// Kiểm tra review thuộc về candidateId.
        /// </summary>
        Task<ServiceResultDto> UpdateReviewAsync(int reviewId, int candidateId, UpdateCompanyReviewDto dto);

        /// <summary>
        /// Ẩn review vi phạm (Admin action).
        /// Đặt Status = 'HIDDEN'.
        /// </summary>
        Task<ServiceResultDto> HideReviewAsync(int reviewId);

        /// <summary>
        /// Hiện lại review đã bị ẩn (Admin action).
        /// Đặt Status = 'VISIBLE'.
        /// </summary>
        Task<ServiceResultDto> ShowReviewAsync(int reviewId);

        /// <summary>
        /// Tính điểm trung bình của một công ty.
        /// Chỉ tính các review có Status = 'VISIBLE'.
        /// </summary>
        Task<CompanyRatingSummaryDto> GetRatingSummaryAsync(int companyId);
    }
}
