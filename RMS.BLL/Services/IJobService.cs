using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IJobService
    {
        // Phía Nhà tuyển dụng (Employer ATS)
        Task<List<EmployerJobItemDto>> GetEmployerJobsAsync(int companyId, string statusFilter = null);
        Task<JobDetailDto> GetJobDetailForEditAsync(int jobId, int companyId);
        Task<ServiceResultDto> CreateJobAsync(CreateJobDto dto, int companyId, int userId);
        Task<ServiceResultDto> UpdateJobAsync(UpdateJobDto dto, int companyId, int userId);
        Task<ServiceResultDto> ChangeJobStatusAsync(int jobId, string newStatus, int companyId, int userId);
        Task<ServiceResultDto> DeleteJobAsync(int jobId, int companyId, int userId);

        // Phía Public / Ứng viên
        Task<List<JobDetailDto>> SearchPublicJobsAsync(JobFilterDto filter);
        Task<JobDetailDto> GetPublicJobDetailAsync(int jobId, int? candidateUserId = null);
    }
}
