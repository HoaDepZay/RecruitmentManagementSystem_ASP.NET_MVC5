using System;
using System.Collections.Generic;
using RMS.Core.Entities;

namespace RMS.BLL.DTOs
{
    public class AdminDashboardAnalyticsDto
    {
        public int FilterDays { get; set; } = 30;

        // 1. KPIs & Growth
        public int TotalUsers { get; set; }
        public int TotalCandidates { get; set; }
        public int NewCandidatesInPeriod { get; set; }
        public int CandidateGrowthPercent { get; set; }
        public int JobSearchEnabledCount { get; set; }
        public int CandidatesWithCvCount { get; set; }

        public int TotalCompanies { get; set; }
        public int ApprovedCompanies { get; set; }
        public int PendingCompanies { get; set; }
        public int NewCompaniesInPeriod { get; set; }

        public int ActiveJobs { get; set; }
        public int NewJobsInPeriod { get; set; }
        public int JobGrowthPercent { get; set; }
        public int ExpiringSoonJobs { get; set; }

        public int TotalApplications { get; set; }
        public int ApplicationsInPeriod { get; set; }
        public int ApplicationGrowthPercent { get; set; }
        public double AvgApplicationsPerJob { get; set; }

        public int PendingReports { get; set; }
        public int TotalReports { get; set; }

        // 2. Recruitment Funnel & Response Time
        public int FunnelPending { get; set; }
        public int FunnelViewed { get; set; }
        public int FunnelInterview { get; set; }
        public int FunnelRejected { get; set; }
        public double EmployerResponseRate { get; set; }
        public double InterviewConversionRate { get; set; }
        public double AvgEmployerResponseHours { get; set; }

        // 3. Time-Series (Daily)
        public List<string> ChartDates { get; set; } = new();
        public List<int> DailyNewJobs { get; set; } = new();
        public List<int> DailyNewApplications { get; set; } = new();
        public List<int> DailyNewUsers { get; set; } = new();

        // 4. Supply vs Demand
        public List<CategorySupplyDemandDto> TopCategories { get; set; } = new();
        public List<CategorySupplyDemandDto> AllCategories { get; set; } = new();
        public List<SubCategorySupplyDemandDto> TopSubCategories { get; set; } = new();
        public List<LocationStatDto> TopLocations { get; set; } = new();
        public List<SkillStatDto> TopSkills { get; set; } = new();
        public Dictionary<string, int> JobTypeCounts { get; set; } = new();
        public decimal AvgOfferedSalary { get; set; }
        public decimal AvgDesiredSalary { get; set; }

        // 5. Top Performers & Moderation
        public List<TopCompanyStatDto> TopCompanies { get; set; } = new();
        public List<TopJobStatDto> TopHotJobs { get; set; } = new();
        public Dictionary<string, int> ReportReasonCounts { get; set; } = new();

        // 6. Recent Activity
        public List<Company> RecentCompanies { get; set; } = new();
        public List<Job> RecentJobs { get; set; } = new();
        public Dictionary<int, string> CompaniesDict { get; set; } = new();
    }

    public class CategorySupplyDemandDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryCount { get; set; }
        public int ActiveJobsCount { get; set; }
        public int ApplicationsCount { get; set; }
        public int CandidateDemandCount { get; set; }
    }

    public class SubCategorySupplyDemandDto
    {
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ActiveJobsCount { get; set; }
        public int ApplicationsCount { get; set; }
        public int CandidateDemandCount { get; set; }
    }

    public class LocationStatDto
    {
        public string LocationName { get; set; }
        public int ActiveJobsCount { get; set; }
        public int CandidateDemandCount { get; set; }
    }

    public class SkillStatDto
    {
        public string SkillName { get; set; }
        public int Count { get; set; }
    }

    public class TopCompanyStatDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string TaxCode { get; set; }
        public int ActiveJobsCount { get; set; }
        public int TotalApplications { get; set; }
        public double ResponseRatePercent { get; set; }
        public double? AvgRating { get; set; }
    }

    public class TopJobStatDto
    {
        public int JobId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public int ApplicationsCount { get; set; }
        public int InterviewCount { get; set; }
        public string Status { get; set; }
    }
}
