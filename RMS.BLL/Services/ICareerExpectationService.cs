using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý kỳ vọng nghề nghiệp của ứng viên.
    /// Xử lý nghiệp vụ UC-C09.
    /// </summary>
    public interface ICareerExpectationService
    {
        /// <summary>Lấy kỳ vọng nghề nghiệp của ứng viên (trả về null nếu chưa có)</summary>
        Task<CareerExpectationDto> GetExpectationAsync(int candidateId);

        /// <summary>
        /// Tạo mới hoặc cập nhật kỳ vọng nghề nghiệp (Upsert).
        /// BR-C20: DesiredSalaryMin <= DesiredSalaryMax.
        /// BR-C21: DesiredJobType phải hợp lệ.
        /// </summary>
        Task<ServiceResultDto> UpsertExpectationAsync(int candidateId, UpsertCareerExpectationDto dto);
    }
}
