using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý hồ sơ ứng viên và hồ sơ công khai.
    /// Xử lý các nghiệp vụ UC-C08 (Public Profile).
    /// </summary>
    public interface ICandidateService
    {
        /// <summary>Lấy thông tin hồ sơ đầy đủ của ứng viên theo UserId</summary>
        Task<CandidateProfileDto> GetCandidateByUserIdAsync(int userId);

        /// <summary>Cập nhật thông tin hồ sơ cơ bản của ứng viên</summary>
        Task<ServiceResultDto> UpdateCandidateProfileAsync(int userId, UpdateCandidateDto dto);

        /// <summary>Bật/tắt trạng thái đang tìm việc (JobSearchStatus)</summary>
        Task<ServiceResultDto> UpdateJobSearchStatusAsync(int candidateId, bool status);

        /// <summary>
        /// Tìm kiếm ứng viên có hồ sơ công khai (IsPublicProfile = true).
        /// Dành cho Nhà tuyển dụng.
        /// </summary>
        Task<List<PublicCandidateDto>> GetPublicCandidatesAsync(CandidateSearchDto searchDto);
    }
}
