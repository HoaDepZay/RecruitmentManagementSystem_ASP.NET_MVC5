using System;
using System.Collections.Generic;

namespace RMS.Web.Areas.Admin.Models
{
    public class EmployerRequestItemDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string TaxCode { get; set; }
        public string Address { get; set; }
        public string Website { get; set; }
        public string Phone { get; set; }
        public string ContactName { get; set; }
        public string LogoUrl { get; set; }
        public string BusinessLicenseUrl { get; set; }
        public string Status { get; set; } // PENDING, APPROVED, REJECTED, BLOCKED
        public string RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public int? OwnerUserId { get; set; }
        public string OwnerEmail { get; set; }
        public bool OwnerEmailVerified { get; set; }
        public string OwnerStatus { get; set; }
        public int TotalJobs { get; set; }

        // Pre-screening Risk Assessment
        public string RiskLevel { get; set; } // HIGH_TRUST, MEDIUM, WARNING
        public List<string> RiskNotes { get; set; } = new();
    }

    public class EmployerRequestIndexViewModel
    {
        public List<EmployerRequestItemDto> Companies { get; set; } = new();
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int BlockedCount { get; set; }
        public int AllCount { get; set; }
        public string CurrentStatus { get; set; } = "PENDING";
        public string SearchQuery { get; set; }
    }

    public class JobReportItemDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string JobStatus { get; set; }
        public DateTime? JobDeadline { get; set; }

        public int? ReporterUserId { get; set; }
        public string ReporterEmail { get; set; }
        public string ReporterName { get; set; }

        public string Reason { get; set; } // FRAUD, INACCURATE, FEES, INAPPROPRIATE, EXPIRED, OTHER
        public string ReasonText { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // PENDING, RESOLVED, DISMISSED
        public string AdminNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class JobReportIndexViewModel
    {
        public List<JobReportItemDto> Reports { get; set; } = new();
        public int PendingCount { get; set; }
        public int ResolvedCount { get; set; }
        public int DismissedCount { get; set; }
        public int AllCount { get; set; }
        public string CurrentStatus { get; set; } = "PENDING";
        public string SearchQuery { get; set; }
    }

    public class AdminUserDetailViewModel
    {
        public RMS.Core.Entities.User User { get; set; }

        // Candidate details
        public RMS.Core.Entities.Candidate Candidate { get; set; }
        public RMS.Core.Entities.CandidateCareerExpectation Expectation { get; set; }
        public string DesiredLocationName { get; set; }
        public string DesiredCategoryName { get; set; }
        public List<RMS.Core.Entities.CandidateSkill> Skills { get; set; } = new();
        public List<RMS.Core.Entities.CandidateExperience> Experiences { get; set; } = new();
        public List<RMS.Core.Entities.CandidateEducation> Educations { get; set; } = new();
        public List<RMS.Core.Entities.CandidateCv> Cvs { get; set; } = new();
        public int AppliedJobsCount { get; set; }
        public int SavedJobsCount { get; set; }
        public int FollowedCompaniesCount { get; set; }

        // Employer details
        public RMS.Core.Entities.Company Company { get; set; }
        public string CompanyRole { get; set; }
        public int TotalCompanyMembers { get; set; }
        public int TotalCompanyJobs { get; set; }
        public List<RMS.Core.Entities.Job> CompanyJobs { get; set; } = new();
    }

    public class AdminEmployerListItemDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string UserStatus { get; set; }
        public bool IsEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }

        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string TaxCode { get; set; }
        public string CompanyStatus { get; set; }
        public string LogoUrl { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string CompanyRole { get; set; }
        public int TotalJobs { get; set; }
    }

    public class AdminCandidateListItemDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string UserStatus { get; set; }
        public bool IsEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }

        public int? CandidateId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        public string Headline { get; set; }
        public bool JobSearchStatus { get; set; }
        public int AppliedCount { get; set; }
        public int CvsCount { get; set; }
    }
}
