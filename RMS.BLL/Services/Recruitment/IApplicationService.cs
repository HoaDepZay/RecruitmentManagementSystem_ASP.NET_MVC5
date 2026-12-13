using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IApplicationService
    {
        // Phía Ứng viên (Candidate)
        Task<ServiceResultDto> ApplyJobAsync(ApplyJobDto dto, int candidateUserId);
        Task<List<CandidateApplicationHistoryDto>> GetCandidateApplicationsAsync(int candidateUserId);
        Task<CandidateInterviewInvitationDto> GetCandidateInterviewInvitationAsync(int applicationId, int candidateUserId);
        Task<ServiceResultDto> RespondToOfferAsync(int applicationId, int candidateUserId, bool accept, string note = null);
        Task<ServiceResultDto> ToggleSaveJobAsync(int jobId, int candidateUserId);

        // Phía Nhà tuyển dụng (Employer ATS)
        Task<List<JobApplicationItemDto>> GetJobApplicationsAsync(int jobId, int companyId, string statusFilter = null);
        Task<List<InterviewCalendarEventDto>> GetEmployerInterviewCalendarAsync(int companyId);
        Task<JobApplicationItemDto> GetApplicationDetailAsync(int applicationId, int companyId, int userId);
        System.DateTime? GetApplicationInterviewTime(int applicationId);
        Task<JobOfferDetailDto> GetLatestOfferForApplicationAsync(int applicationId);
        Dictionary<int, JobOfferDetailDto> GetLatestOffersByApplicationIds(IEnumerable<int> applicationIds);
        Task<ServiceResultDto> SendStructuredOfferAsync(SendOfferDto dto, int companyId, int userId);
        Task<ServiceResultDto> UpdateApplicationStatusAsync(UpdateApplicationStatusDto dto, int companyId, int userId);
    }
}
