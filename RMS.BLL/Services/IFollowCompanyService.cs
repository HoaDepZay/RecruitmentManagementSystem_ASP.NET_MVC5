using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý Follow Company (Theo dõi Công ty).
    /// Xử lý nghiệp vụ UC-C07.
    /// </summary>
    public interface IFollowCompanyService
    {
        /// <summary>
        /// Follow một công ty.
        /// Nếu đã follow rồi thì không làm gì (idempotent).
        /// </summary>
        Task<ServiceResultDto> FollowCompanyAsync(int candidateId, int companyId);

        /// <summary>
        /// Unfollow một công ty.
        /// Nếu chưa follow thì không làm gì (idempotent).
        /// </summary>
        Task<ServiceResultDto> UnfollowCompanyAsync(int candidateId, int companyId);

        /// <summary>Toggle follow/unfollow. Trả về true nếu sau thao tác đang follow.</summary>
        Task<ServiceResultDto> ToggleFollowAsync(int candidateId, int companyId);

        /// <summary>Lấy danh sách công ty mà ứng viên đang follow</summary>
        Task<List<int>> GetFollowedCompanyIdsAsync(int candidateId);

        /// <summary>Kiểm tra ứng viên có đang follow công ty không</summary>
        Task<bool> IsFollowingAsync(int candidateId, int companyId);

        /// <summary>
        /// Gửi thông báo đến tất cả ứng viên đang follow công ty khi có job mới.
        /// Gọi từ JobService sau khi tạo job thành công.
        /// </summary>
        Task NotifyFollowersAsync(int companyId, int jobId);
    }
}
