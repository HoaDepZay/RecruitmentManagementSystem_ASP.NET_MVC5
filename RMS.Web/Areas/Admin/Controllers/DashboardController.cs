using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Web.Helpers;
using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    public class DashboardController : Controller
    {
        private readonly IAdminAnalyticsService _analyticsService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly ITrustSafetyService _trustSafetyService;

        public DashboardController(
            IAdminAnalyticsService analyticsService,
            ISubscriptionService subscriptionService,
            ITrustSafetyService trustSafetyService)
        {
            _analyticsService = analyticsService;
            _subscriptionService = subscriptionService;
            _trustSafetyService = trustSafetyService;
        }

        [HttpGet]
        [RequirePermission("ANALYTICS.DASHBOARD")]
        public async Task<ActionResult> Index(int days = 30)
        {
            days = NormalizeDays(days);
            var analytics = await _analyticsService.GetDashboardAnalyticsAsync(days);
            ViewBag.SubscriptionSummary = _subscriptionService.GetRevenueSummary();
            return View(analytics);
        }

        [HttpGet]
        [RequirePermission("ANALYTICS.FUNNEL")]
        public async Task<ActionResult> RecruitmentFunnel(int days = 30)
        {
            days = NormalizeDays(days);
            var analytics = await _analyticsService.GetDashboardAnalyticsAsync(days);
            return View(analytics);
        }

        [HttpGet]
        [RequirePermission("ANALYTICS.CATEGORY")]
        public async Task<ActionResult> CategoryAnalytics(int days = 30, string search = null, int page = 1)
        {
            days = NormalizeDays(days);
            var analytics = await _analyticsService.GetDashboardAnalyticsAsync(days);

            var subsByCat = analytics.TopSubCategories
                .GroupBy(s => s.CategoryId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var filteredCategories = analytics.AllCategories.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                filteredCategories = filteredCategories.Where(c =>
                    (!string.IsNullOrEmpty(c.CategoryName) && c.CategoryName.ToLower().Contains(term)) ||
                    (subsByCat.ContainsKey(c.CategoryId) && subsByCat[c.CategoryId].Any(s => !string.IsNullOrEmpty(s.SubCategoryName) && s.SubCategoryName.ToLower().Contains(term)))
                );
            }

            var (pagedCategories, pagination) = PaginationHelper.Paginate(filteredCategories.ToList(), page, 6, "indigo");

            ViewBag.PagedCategories = pagedCategories;
            ViewBag.SubCategoriesByCat = subsByCat;
            ViewBag.Pagination = pagination;
            ViewBag.Search = search;

            return View(analytics);
        }

        [HttpGet]
        [RequirePermission("ANALYTICS.MARKET")]
        public async Task<ActionResult> MarketInsights(int days = 30)
        {
            days = NormalizeDays(days);
            var analytics = await _analyticsService.GetDashboardAnalyticsAsync(days);
            return View(analytics);
        }

        private static int NormalizeDays(int days)
        {
            return (days == 7 || days == 30 || days == 90 || days == 0) ? days : 30;
        }

        [HttpGet]
        [RequirePermission("ANALYTICS.EXPORT")]
        public async Task<ActionResult> ExportCsv(int days = 30)
        {
            var data = await _analyticsService.GetDashboardAnalyticsAsync(days);
            var sb = new StringBuilder();
            sb.AppendLine("Nhóm chỉ số,Chỉ số,Giá trị");
            sb.AppendLine($"Tổng quan,Khoảng thời gian thống kê,{(days == 0 ? "Toàn thời gian" : days + " ngày")}");
            sb.AppendLine($"Tổng quan,Tổng Users,{data.TotalUsers}");
            sb.AppendLine($"Ứng viên,Tổng Ứng viên,{data.TotalCandidates}");
            sb.AppendLine($"Ứng viên,Ứng viên mới trong kỳ,{data.NewCandidatesInPeriod}");
            sb.AppendLine($"Ứng viên,Đang bật tìm việc,{data.JobSearchEnabledCount}");
            sb.AppendLine($"Ứng viên,Đã tải lên CV,{data.CandidatesWithCvCount}");
            sb.AppendLine($"Doanh nghiệp,Tổng Doanh nghiệp,{data.TotalCompanies}");
            sb.AppendLine($"Doanh nghiệp,Đã phê duyệt,{data.ApprovedCompanies}");
            sb.AppendLine($"Doanh nghiệp,Đang chờ duyệt,{data.PendingCompanies}");
            sb.AppendLine($"Việc làm,Tin đang mở,{data.ActiveJobs}");
            sb.AppendLine($"Việc làm,Tin mới trong kỳ,{data.NewJobsInPeriod}");
            sb.AppendLine($"Việc làm,Tin sắp hết hạn (7 ngày),{data.ExpiringSoonJobs}");
            sb.AppendLine($"Phễu ứng tuyển,Tổng đơn ứng tuyển,{data.TotalApplications}");
            sb.AppendLine($"Phễu ứng tuyển,Chờ duyệt (PENDING),{data.FunnelPending}");
            sb.AppendLine($"Phễu ứng tuyển,Đã xem (VIEWED),{data.FunnelViewed}");
            sb.AppendLine($"Phễu ứng tuyển,Mời phỏng vấn (INTERVIEW),{data.FunnelInterview}");
            sb.AppendLine($"Phễu ứng tuyển,Từ chối (REJECTED),{data.FunnelRejected}");
            sb.AppendLine($"Phễu ứng tuyển,Tỷ lệ NTD phản hồi CV (%),{data.EmployerResponseRate}");
            sb.AppendLine($"Phễu ứng tuyển,Tỷ lệ chuyển đổi phỏng vấn (%),{data.InterviewConversionRate}");
            sb.AppendLine($"Phễu ứng tuyển,Thời gian phản hồi TB (giờ),{data.AvgEmployerResponseHours}");
            sb.AppendLine($"Lương,Lương chào tuyển TB (VNĐ),{data.AvgOfferedSalary}");
            sb.AppendLine($"Lương,Lương kỳ vọng TB (VNĐ),{data.AvgDesiredSalary}");
            sb.AppendLine($"Kiểm duyệt,Báo cáo vi phạm chờ xử lý,{data.PendingReports}");
            sb.AppendLine($"Kiểm duyệt,Tổng báo cáo vi phạm,{data.TotalReports}");

            sb.AppendLine();
            sb.AppendLine("Ngành nghề (Category),Số Sub-categories,Tin đang mở,Đơn ứng tuyển,Ứng viên kỳ vọng");
            foreach (var cat in data.AllCategories)
            {
                sb.AppendLine($"\"{cat.CategoryName}\",{cat.SubCategoryCount},{cat.ActiveJobsCount},{cat.ApplicationsCount},{cat.CandidateDemandCount}");
            }

            sb.AppendLine();
            sb.AppendLine("Chuyên môn (Sub-category),Danh mục cha,Tin đang mở,Đơn ứng tuyển,Ứng viên kỳ vọng");
            foreach (var sub in data.TopSubCategories)
            {
                sb.AppendLine($"\"{sub.SubCategoryName}\",\"{sub.CategoryName}\",{sub.ActiveJobsCount},{sub.ApplicationsCount},{sub.CandidateDemandCount}");
            }

            sb.AppendLine();
            sb.AppendLine("Top Doanh nghiệp,Mã số thuế,Tin đang mở,Tổng đơn nhận,Tỷ lệ phản hồi (%)");
            foreach (var comp in data.TopCompanies)
            {
                sb.AppendLine($"\"{comp.CompanyName}\",\"{comp.TaxCode}\",{comp.ActiveJobsCount},{comp.TotalApplications},{comp.ResponseRatePercent}");
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var body = Encoding.UTF8.GetBytes(sb.ToString());
            var bytes = new byte[preamble.Length + body.Length];
            Buffer.BlockCopy(preamble, 0, bytes, 0, preamble.Length);
            Buffer.BlockCopy(body, 0, bytes, preamble.Length, body.Length);

            return File(bytes, "text/csv; charset=utf-8", $"NexusTalent_Admin_Report_{DateTime.Now:yyyyMMdd}.csv");
        }

        [HttpGet]
        [RequirePermission("ANALYTICS.REPORT")]
        public ActionResult ReportAnalytics()
        {
            var model = _trustSafetyService.GetReportDashboard();
            return View(model);
        }
    }
}
