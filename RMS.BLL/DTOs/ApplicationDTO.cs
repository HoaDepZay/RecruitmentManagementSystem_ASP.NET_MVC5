using System;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    public class ApplicationDTO
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int CandidateId { get; set; }
        public int CvId { get; set; }
        public string CoverLetter { get; set; }
        public string Status { get; set; }
        public string EmployerNote { get; set; }
        public DateTime? AppliedAt { get; set; }
    }

    public class ApplyJobDto
    {
        [Required(ErrorMessage = "Thiếu thông tin công việc cần ứng tuyển.")]
        public int JobId { get; set; }

        public int? CvId { get; set; }

        public string CoverLetter { get; set; }
    }

    public class JobApplicationItemDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string CandidatePhone { get; set; }

        public int CvId { get; set; }
        public string CvName { get; set; }
        public string CvUrl { get; set; }

        public string CoverLetter { get; set; }
        public string Status { get; set; } // 'PENDING', 'VIEWED', 'INTERVIEW', 'REJECTED'
        public string EmployerNote { get; set; }
        public DateTime AppliedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class UpdateApplicationStatusDto
    {
        [Required]
        public int ApplicationId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái mới.")]
        public string NewStatus { get; set; } // 'VIEWED', 'INTERVIEW', 'REJECTED'

        // Thông tin khi mời phỏng vấn
        public string InterviewTime { get; set; }
        public string InterviewLocation { get; set; }
        public string InterviewType { get; set; } = "Trực tiếp"; // 'Trực tiếp', 'Online'

        // Ghi chú hoặc lý do từ chối
        public string Note { get; set; }

        public bool SendEmail { get; set; } = true;
    }

    public class CandidateApplicationHistoryDto
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string Status { get; set; }
        public string EmployerNote { get; set; }
        public DateTime AppliedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CandidateInterviewInvitationDto
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string InterviewType { get; set; }
        public string InterviewTime { get; set; }
        public string InterviewLocation { get; set; }
        public string Note { get; set; }
        public DateTime InvitedAt { get; set; }
    }

    public class SendOfferDto
    {
        public int ApplicationId { get; set; }
        public string SalaryText { get; set; }
        public string SalaryType { get; set; } = "GROSS";
        public int WorkingDaysPerWeek { get; set; } = 5;
        public string WorkingHours { get; set; }
        public string WorkMode { get; set; } = "ONSITE";
        public string WorkLocation { get; set; }
        public string Department { get; set; }
        public string EmploymentType { get; set; } = "OFFICIAL";
        public string ProbationDuration { get; set; }
        public string ContractDuration { get; set; }
        public string ReportingManager { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string Benefits { get; set; }
        public string AdditionalNote { get; set; }
        public string AttachmentUrl { get; set; }
        public string AttachmentName { get; set; }
        public bool SendEmail { get; set; } = true;
    }

    public class JobOfferDetailDto
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public string SalaryText { get; set; }
        public string SalaryType { get; set; }
        public int WorkingDaysPerWeek { get; set; }
        public string WorkingHours { get; set; }
        public string WorkMode { get; set; }
        public string WorkModeLabel { get; set; }
        public string WorkLocation { get; set; }
        public string Department { get; set; }
        public string EmploymentType { get; set; }
        public string EmploymentTypeLabel { get; set; }
        public string ProbationDuration { get; set; }
        public string ContractDuration { get; set; }
        public string ReportingManager { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string Benefits { get; set; }
        public string AdditionalNote { get; set; }
        public string AttachmentUrl { get; set; }
        public string AttachmentName { get; set; }
        public string Status { get; set; }
        public string CandidateResponseNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }

    public class ServiceResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
