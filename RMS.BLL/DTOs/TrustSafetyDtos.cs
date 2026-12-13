using System;
using System.Collections.Generic;
using System.IO;

namespace RMS.BLL.DTOs
{
    public class ReportReasonInfo
    {
        public string Code { get; set; }
        public string Label { get; set; }
        public string ShortLabel { get; set; }
        public bool IsScamCategory { get; set; }
        public string ColorHex { get; set; }
    }

    public class ReportEligibilityDto
    {
        public bool CanReport { get; set; }
        public string Message { get; set; }
        public int EligibilityDays { get; set; } = 7;
    }

    public class EvidenceUploadInput
    {
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long Length { get; set; }
    }

    public class SubmitReportRequestDto
    {
        public string TargetType { get; set; } = "JOB"; // JOB | COMPANY
        public int TargetId { get; set; }
        public string Reason { get; set; }
        public string Description { get; set; }
        public string? SuspectContact { get; set; }
        public List<EvidenceUploadInput> EvidenceFiles { get; set; } = new List<EvidenceUploadInput>();
    }

    public class GroupedReportTargetDto
    {
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string CompanyName { get; set; }
        public int? CompanyId { get; set; }
        public string TargetStatus { get; set; }
        public int PendingCount { get; set; }
        public int TotalReportCount { get; set; }
        public int TotalTrustWeight { get; set; }
        public int EvidenceCount { get; set; }
        public bool HasHighRisk { get; set; }
        public string TopReasonCode { get; set; }
        public string TopReasonLabel { get; set; }
        public string AggregateStatus { get; set; } // PENDING, UNDER_REVIEW, RESOLVED, DISMISSED
        public DateTime LatestReportAt { get; set; }
    }

    public class ReportEvidenceDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReportDetailEntryDto
    {
        public int Id { get; set; }
        public string ReporterName { get; set; }
        public string ReporterEmail { get; set; }
        public string Reason { get; set; }
        public string ReasonLabel { get; set; }
        public bool IsScamCategory { get; set; }
        public string Description { get; set; }
        public string? SuspectContact { get; set; }
        public int TrustWeight { get; set; }
        public bool IsHighRisk { get; set; }
        public string? MatchedKeywords { get; set; }
        public string Status { get; set; }
        public string? AdminNote { get; set; }
        public string? ActionTaken { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public List<ReportEvidenceDto> Evidences { get; set; } = new List<ReportEvidenceDto>();
    }

    public class TargetReportDetailDto
    {
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string TargetStatus { get; set; }
        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyTaxCode { get; set; }
        public string? CompanyAddress { get; set; }
        public string CompanyStatus { get; set; }
        public int ActiveJobCount { get; set; }
        public int PriorResolvedViolations { get; set; }
        public int PendingCount { get; set; }
        public int TotalTrustWeight { get; set; }
        public bool HasHighRisk { get; set; }
        public List<ReportDetailEntryDto> Reports { get; set; } = new List<ReportDetailEntryDto>();
    }

    public class CandidateReportHistoryDto
    {
        public int Id { get; set; }
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string CompanyName { get; set; }
        public string Reason { get; set; }
        public string ReasonLabel { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string TargetStatus { get; set; }
        public string? AdminNote { get; set; }
        public int EvidenceCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class ReportReasonStatDto
    {
        public string Code { get; set; }
        public string Label { get; set; }
        public string ShortLabel { get; set; }
        public bool IsScamCategory { get; set; }
        public string ColorHex { get; set; }
        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
        public int ResolvedCount { get; set; }
    }

    public class ReportDailyTrendDto
    {
        public string DateLabel { get; set; }
        public int TotalReports { get; set; }
        public int ScamReports { get; set; }
        public int ResolvedReports { get; set; }
    }

    public class ReportDashboardDto
    {
        public int TotalReports { get; set; }
        public int PendingReports { get; set; }
        public int UnderReviewTargets { get; set; }
        public int ResolvedReports { get; set; }
        public int DismissedReports { get; set; }
        public int ScamCategoryCount { get; set; }
        public int HighRiskCount { get; set; }
        public int ActiveBlacklistCount { get; set; }
        public double ResolutionRatePercent { get; set; }
        public List<ReportReasonStatDto> ReasonStats { get; set; } = new List<ReportReasonStatDto>();
        public List<ReportDailyTrendDto> DailyTrends { get; set; } = new List<ReportDailyTrendDto>();
        public List<GroupedReportTargetDto> PriorityTargets { get; set; } = new List<GroupedReportTargetDto>();
    }

    public class TrustSafetySettingDto
    {
        public int MinIndependentReports { get; set; } = 3;
        public int MinTrustWeightScore { get; set; } = 7;
        public int WindowHours { get; set; } = 48;
        public int MinHighRiskEvidenceReports { get; set; } = 2;
        public int ApplyEligibilityDays { get; set; } = 7;
        public int AlertApplicantsDays { get; set; } = 7;
        public int MaxReportsPerDay { get; set; } = 5;
        public bool AutoQuarantineEnabled { get; set; } = true;
        public string HighRiskKeywords { get; set; } = "";
        public DateTime UpdatedAt { get; set; }
    }

    public class EntityBlacklistDto
    {
        public int Id { get; set; }
        public string EntityType { get; set; }
        public string EntityValue { get; set; }
        public string? Reason { get; set; }
        public int? SourceCompanyId { get; set; }
        public string? SourceCompanyName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CompanyPenaltyItemDto
    {
        public string TargetType { get; set; } // "JOB" | "COMPANY"
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string TargetStatus { get; set; }
        public string ActionTaken { get; set; }
        public string AdminNote { get; set; }
        public DateTime? PenalizedAt { get; set; }
        public int ReportCount { get; set; }
        public string LatestReasonLabel { get; set; }
        public bool HasPendingAppeal { get; set; }
        public string? LatestAppealStatus { get; set; }
        public string? LatestAppealAdminNote { get; set; }
    }

    public class PenaltyAppealDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string SubmittedByName { get; set; }
        public string Reason { get; set; }
        public string? EvidenceNote { get; set; }
        public string Status { get; set; }
        public string? AdminNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }

    public class PenalizedTargetDto
    {
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyTaxCode { get; set; }
        public string Status { get; set; }
        public string? LatestAdminNote { get; set; }
        public string? ActionTaken { get; set; }
        public int ResolvedReportCount { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
