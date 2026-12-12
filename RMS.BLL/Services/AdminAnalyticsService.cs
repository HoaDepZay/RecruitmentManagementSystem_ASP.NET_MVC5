using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class AdminAnalyticsService : IAdminAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminAnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<AdminDashboardAnalyticsDto> GetDashboardAnalyticsAsync(int filterDays = 30)
        {
            var today = DateTime.Today;
            DateTime? periodStart = filterDays > 0 ? today.AddDays(-(filterDays - 1)) : (DateTime?)null;
            DateTime? prevStart = filterDays > 0 ? today.AddDays(-(filterDays * 2 - 1)) : (DateTime?)null;

            var users = _unitOfWork.Users.GetAll().Where(u => !u.IsDeleted).ToList();
            var candidates = _unitOfWork.Candidates.GetAll().Where(c => !c.IsDeleted).ToList();
            var cvs = _unitOfWork.CandidateCvs.GetAll().Where(cv => !cv.IsDeleted).ToList();
            var skills = _unitOfWork.CandidateSkills.GetAll().ToList();
            var expectations = _unitOfWork.CandidateCareerExpectations.GetAll().ToList();

            var companies = _unitOfWork.Companies.GetAll().Where(c => !c.IsDeleted).ToList();
            var reviews = _unitOfWork.CompanyReviews.GetAll().Where(r => r.Status == "VISIBLE").ToList();
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => !j.IsDeleted).ToList();
            var applications = _unitOfWork.Applications.GetAll().Where(a => !a.IsDeleted).ToList();
            var appHistories = _unitOfWork.ApplicationHistories.GetAll().ToList();
            var jobReports = _unitOfWork.JobReports.GetAll().ToList();

            var categories = _unitOfWork.Categories.GetAll().ToList();
            var subCategories = _unitOfWork.SubCategories.GetAll().ToList();
            var locations = _unitOfWork.Locations.GetAll().ToList();
            var jobCategories = _unitOfWork.JobCategories.GetAll().ToList();
            var jobSubCategories = _unitOfWork.JobSubCategories.GetAll().ToList();
            var jobLocations = _unitOfWork.JobLocations.GetAll().ToList();

            var dto = new AdminDashboardAnalyticsDto
            {
                FilterDays = filterDays,
                TotalUsers = users.Count,
                TotalCandidates = candidates.Count,
                JobSearchEnabledCount = candidates.Count(c => c.JobSearchStatus),
                CandidatesWithCvCount = cvs.Select(cv => cv.CandidateId).Distinct().Count(),

                TotalCompanies = companies.Count,
                ApprovedCompanies = companies.Count(c => string.Equals(c.Status, "APPROVED", StringComparison.OrdinalIgnoreCase)),
                PendingCompanies = companies.Count(c => string.Equals(c.Status, "PENDING", StringComparison.OrdinalIgnoreCase)),

                ActiveJobs = jobs.Count(j => j.Status == "PUBLISHED" && j.Deadline >= today),
                ExpiringSoonJobs = jobs.Count(j => j.Status == "PUBLISHED" && j.Deadline >= today && j.Deadline <= today.AddDays(7)),

                TotalApplications = applications.Count,
                AvgApplicationsPerJob = jobs.Count > 0 ? Math.Round((double)applications.Count / jobs.Count, 1) : 0,

                PendingReports = jobReports.Count(r => string.Equals(r.Status, "PENDING", StringComparison.OrdinalIgnoreCase)),
                TotalReports = jobReports.Count,
                CompaniesDict = companies.ToDictionary(c => c.Id, c => c.CompanyName)
            };

            // Growth calculation
            if (periodStart.HasValue && prevStart.HasValue)
            {
                dto.NewCandidatesInPeriod = candidates.Count(c => c.CreatedAt >= periodStart.Value);
                var prevCand = candidates.Count(c => c.CreatedAt >= prevStart.Value && c.CreatedAt < periodStart.Value);
                dto.CandidateGrowthPercent = CalcGrowth(dto.NewCandidatesInPeriod, prevCand);

                dto.NewCompaniesInPeriod = companies.Count(c => c.CreatedAt >= periodStart.Value);

                dto.NewJobsInPeriod = jobs.Count(j => j.CreatedAt >= periodStart.Value);
                var prevJobs = jobs.Count(j => j.CreatedAt >= prevStart.Value && j.CreatedAt < periodStart.Value);
                dto.JobGrowthPercent = CalcGrowth(dto.NewJobsInPeriod, prevJobs);

                dto.ApplicationsInPeriod = applications.Count(a => a.AppliedAt >= periodStart.Value);
                var prevApps = applications.Count(a => a.AppliedAt >= prevStart.Value && a.AppliedAt < periodStart.Value);
                dto.ApplicationGrowthPercent = CalcGrowth(dto.ApplicationsInPeriod, prevApps);
            }
            else
            {
                dto.NewCandidatesInPeriod = candidates.Count;
                dto.NewCompaniesInPeriod = companies.Count;
                dto.NewJobsInPeriod = jobs.Count;
                dto.ApplicationsInPeriod = applications.Count;
            }

            // Funnel (filtered by period if selected)
            var periodApps = periodStart.HasValue
                ? applications.Where(a => a.AppliedAt >= periodStart.Value).ToList()
                : applications;

            dto.FunnelPending = periodApps.Count(a => a.Status == "PENDING");
            dto.FunnelViewed = periodApps.Count(a => a.Status == "VIEWED");
            dto.FunnelInterview = periodApps.Count(a => a.Status == "INTERVIEW");
            dto.FunnelRejected = periodApps.Count(a => a.Status == "REJECTED");

            if (periodApps.Count > 0)
            {
                int responded = periodApps.Count(a => a.Status != "PENDING");
                dto.EmployerResponseRate = Math.Round((double)responded * 100 / periodApps.Count, 1);
                dto.InterviewConversionRate = Math.Round((double)dto.FunnelInterview * 100 / periodApps.Count, 1);
            }

            // Avg Employer response hours
            var firstHistoryByApp = appHistories
                .Where(h => h.NewStatus != "PENDING")
                .GroupBy(h => h.ApplicationId)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.CreatedAt).First());

            var responseHours = new List<double>();
            foreach (var app in periodApps)
            {
                if (firstHistoryByApp.TryGetValue(app.Id, out var hist))
                {
                    var diff = (hist.CreatedAt - app.AppliedAt).TotalHours;
                    if (diff >= 0 && diff <= 24 * 60) responseHours.Add(diff);
                }
            }
            dto.AvgEmployerResponseHours = responseHours.Any() ? Math.Round(responseHours.Average(), 1) : 0;

            // Time-series chart (last 14 or 30 days max for readable chart)
            int chartDays = filterDays == 7 ? 7 : 14;
            for (int i = chartDays - 1; i >= 0; i--)
            {
                var d = today.AddDays(-i);
                dto.ChartDates.Add(d.ToString("dd/MM"));
                dto.DailyNewJobs.Add(jobs.Count(j => j.CreatedAt.Date == d));
                dto.DailyNewApplications.Add(applications.Count(a => a.AppliedAt.Date == d));
                dto.DailyNewUsers.Add(users.Count(u => u.CreatedAt.Date == d));
            }

            // Supply vs Demand by Category
            var activeJobsList = jobs.Where(j => j.Status == "PUBLISHED" && j.Deadline >= today).ToList();
            var activeJobIds = activeJobsList.Select(j => j.Id).ToHashSet();
            var appsByJobId = applications.GroupBy(a => a.JobId).ToDictionary(g => g.Key, g => g.Count());

            var catDict = categories.ToDictionary(c => c.Id, c => c.Name);

            dto.AllCategories = categories.Select(cat =>
            {
                var catJobIds = jobCategories.Where(jc => jc.CategoryId == cat.Id && activeJobIds.Contains(jc.JobId))
                    .Select(jc => jc.JobId).Distinct().ToList();
                var appCount = catJobIds.Sum(jid => appsByJobId.ContainsKey(jid) ? appsByJobId[jid] : 0);
                var candDemand = expectations.Count(e => e.DesiredCategoryId == cat.Id);
                return new CategorySupplyDemandDto
                {
                    CategoryId = cat.Id,
                    CategoryName = cat.Name,
                    SubCategoryCount = subCategories.Count(s => s.CategoryId == cat.Id),
                    ActiveJobsCount = catJobIds.Count,
                    ApplicationsCount = appCount,
                    CandidateDemandCount = candDemand
                };
            })
            .OrderByDescending(x => x.ActiveJobsCount + x.ApplicationsCount)
            .ThenBy(x => x.CategoryName)
            .ToList();

            dto.TopCategories = dto.AllCategories.Take(8).ToList();

            // Supply vs Demand by Sub-category
            dto.TopSubCategories = subCategories.Select(sub =>
            {
                var subJobIds = jobSubCategories.Where(jsc => jsc.SubCategoryId == sub.Id && activeJobIds.Contains(jsc.JobId))
                    .Select(jsc => jsc.JobId).Distinct().ToList();
                var appCount = subJobIds.Sum(jid => appsByJobId.ContainsKey(jid) ? appsByJobId[jid] : 0);
                var candDemand = expectations.Count(e => e.DesiredSubCategoryId == sub.Id);
                return new SubCategorySupplyDemandDto
                {
                    SubCategoryId = sub.Id,
                    SubCategoryName = sub.Name,
                    CategoryId = sub.CategoryId,
                    CategoryName = catDict.ContainsKey(sub.CategoryId) ? catDict[sub.CategoryId] : "Khác",
                    ActiveJobsCount = subJobIds.Count,
                    ApplicationsCount = appCount,
                    CandidateDemandCount = candDemand
                };
            })
            .OrderByDescending(x => x.ActiveJobsCount + x.ApplicationsCount + x.CandidateDemandCount)
            .ThenBy(x => x.SubCategoryName)
            .ToList();

            // Locations
            dto.TopLocations = locations.Select(loc =>
            {
                var locJobs = jobLocations.Where(jl => jl.LocationId == loc.Id && activeJobIds.Contains(jl.JobId))
                    .Select(jl => jl.JobId).Distinct().Count();
                var candDemand = expectations.Count(e => e.DesiredLocationId == loc.Id);
                return new LocationStatDto
                {
                    LocationName = loc.Name,
                    ActiveJobsCount = locJobs,
                    CandidateDemandCount = candDemand
                };
            })
            .OrderByDescending(x => x.ActiveJobsCount)
            .Take(6)
            .ToList();

            // Top Skills
            dto.TopSkills = skills
                .Where(s => !string.IsNullOrWhiteSpace(s.SkillName))
                .GroupBy(s => s.SkillName.Trim())
                .Select(g => new SkillStatDto { SkillName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            // JobType Breakdown
            dto.JobTypeCounts = activeJobsList
                .GroupBy(j => string.IsNullOrWhiteSpace(j.JobType) ? "OTHER" : j.JobType.ToUpperInvariant())
                .ToDictionary(g => g.Key, g => g.Count());

            // Salary Benchmark
            var offeredSalaries = activeJobsList
                .Where(j => !j.IsSalaryAgreement && (j.SalaryMin.HasValue || j.SalaryMax.HasValue))
                .Select(j => ((j.SalaryMin ?? j.SalaryMax ?? 0) + (j.SalaryMax ?? j.SalaryMin ?? 0)) / 2m)
                .Where(v => v > 0)
                .ToList();
            dto.AvgOfferedSalary = offeredSalaries.Any() ? Math.Round(offeredSalaries.Average(), 0) : 0;

            var desiredSalaries = expectations
                .Where(e => e.DesiredSalaryMin.HasValue || e.DesiredSalaryMax.HasValue)
                .Select(e => ((e.DesiredSalaryMin ?? e.DesiredSalaryMax ?? 0) + (e.DesiredSalaryMax ?? e.DesiredSalaryMin ?? 0)) / 2m)
                .Where(v => v > 0)
                .ToList();
            dto.AvgDesiredSalary = desiredSalaries.Any() ? Math.Round(desiredSalaries.Average(), 0) : 0;

            // Top Companies
            dto.TopCompanies = companies
                .Where(c => string.Equals(c.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
                .Select(c =>
                {
                    var compJobs = jobs.Where(j => j.CompanyId == c.Id).ToList();
                    var compJobIds = compJobs.Select(j => j.Id).ToHashSet();
                    var compApps = applications.Where(a => compJobIds.Contains(a.JobId)).ToList();
                    var compReviews = reviews.Where(r => r.CompanyId == c.Id).ToList();
                    double respRate = compApps.Count > 0
                        ? Math.Round((double)compApps.Count(a => a.Status != "PENDING") * 100 / compApps.Count, 1)
                        : 0;
                    return new TopCompanyStatDto
                    {
                        CompanyId = c.Id,
                        CompanyName = c.CompanyName,
                        TaxCode = c.TaxCode,
                        ActiveJobsCount = compJobs.Count(j => j.Status == "PUBLISHED" && j.Deadline >= today),
                        TotalApplications = compApps.Count,
                        ResponseRatePercent = respRate,
                        AvgRating = compReviews.Any() ? Math.Round(compReviews.Average(r => r.Rating), 1) : (double?)null
                    };
                })
                .OrderByDescending(x => x.TotalApplications)
                .ThenByDescending(x => x.ActiveJobsCount)
                .Take(5)
                .ToList();

            // Top Hot Jobs
            dto.TopHotJobs = jobs
                .Select(j =>
                {
                    var jApps = applications.Where(a => a.JobId == j.Id).ToList();
                    return new TopJobStatDto
                    {
                        JobId = j.Id,
                        Title = j.Title,
                        CompanyName = dto.CompaniesDict.ContainsKey(j.CompanyId) ? dto.CompaniesDict[j.CompanyId] : "Doanh nghiệp",
                        ApplicationsCount = jApps.Count,
                        InterviewCount = jApps.Count(a => a.Status == "INTERVIEW"),
                        Status = j.Status
                    };
                })
                .OrderByDescending(x => x.ApplicationsCount)
                .Take(5)
                .ToList();

            // Violation Reports Breakdown
            dto.ReportReasonCounts = jobReports
                .GroupBy(r => string.IsNullOrWhiteSpace(r.Reason) ? "OTHER" : r.Reason.ToUpperInvariant())
                .ToDictionary(g => g.Key, g => g.Count());

            dto.RecentCompanies = companies.OrderByDescending(c => c.CreatedAt).Take(5).ToList();
            dto.RecentJobs = jobs.OrderByDescending(j => j.CreatedAt).Take(5).ToList();

            return Task.FromResult(dto);
        }

        private static int CalcGrowth(int current, int previous)
        {
            if (previous <= 0) return current > 0 ? 100 : 0;
            return (int)Math.Round(((double)(current - previous) / previous) * 100);
        }
    }
}
