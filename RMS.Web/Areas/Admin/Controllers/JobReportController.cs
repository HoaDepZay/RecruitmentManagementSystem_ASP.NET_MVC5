using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("REPORT.VIEW")]
    public class JobReportController : Controller
    {
        private readonly ITrustSafetyService _trustSafetyService;

        public JobReportController(ITrustSafetyService trustSafetyService)
        {
            _trustSafetyService = trustSafetyService;
        }

        private int GetAdminUserId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        [HttpGet]
        public ActionResult Index(string status = "PENDING", string targetType = "ALL", bool highRiskOnly = false, string q = "", int page = 1)
        {
            var allTargets = _trustSafetyService.GetGroupedReportTargets("ALL", "ALL", false, "");
            var penalizedTargets = _trustSafetyService.GetPenalizedTargets(targetType, q);
            var appeals = _trustSafetyService.GetPenaltyAppeals("ALL");

            ViewBag.PendingTargetsCount = allTargets.Count(t => t.AggregateStatus == "PENDING" || t.AggregateStatus == "UNDER_REVIEW");
            ViewBag.UnderReviewCount = allTargets.Count(t => t.AggregateStatus == "UNDER_REVIEW");
            ViewBag.ResolvedTargetsCount = allTargets.Count(t => t.AggregateStatus == "RESOLVED");
            ViewBag.DismissedTargetsCount = allTargets.Count(t => t.AggregateStatus == "DISMISSED");
            ViewBag.AllTargetsCount = allTargets.Count;
            ViewBag.PenalizedCount = _trustSafetyService.GetPenalizedTargets("ALL", "").Count;
            ViewBag.PendingAppealsCount = appeals.Count(a => a.Status == "PENDING");

            var normStatus = (status ?? "PENDING").Trim().ToUpperInvariant();
            ViewBag.CurrentStatus = normStatus;
            ViewBag.CurrentTargetType = (targetType ?? "ALL").ToUpperInvariant();
            ViewBag.HighRiskOnly = highRiskOnly;
            ViewBag.SearchQuery = q;

            if (normStatus == "PENALIZED")
            {
                ViewBag.PenalizedTargets = penalizedTargets;
                return View(new System.Collections.Generic.List<GroupedReportTargetDto>());
            }

            if (normStatus == "APPEALS")
            {
                ViewBag.Appeals = appeals;
                return View(new System.Collections.Generic.List<GroupedReportTargetDto>());
            }

            var filtered = _trustSafetyService.GetGroupedReportTargets(status, targetType, highRiskOnly, q);
            var (paged, pagination) = PaginationHelper.Paginate(filtered, page, 12, "indigo");
            ViewBag.Pagination = pagination;

            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("REPORT.RESOLVE")]
        public async Task<ActionResult> ReviewAppeal(int appealId, bool approve, string adminNote)
        {
            var (success, message) = await _trustSafetyService.ReviewPenaltyAppealAsync(appealId, GetAdminUserId(), approve, adminNote);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index), new { status = "APPEALS" });
        }

        [HttpGet]
        public ActionResult TargetDetail(string type = "JOB", int id = 0)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            var detail = _trustSafetyService.GetTargetReportDetail(type, id);
            if (detail == null)
            {
                TempData["Error"] = "Không tìm thấy hồ sơ báo cáo cho đối tượng này.";
                return RedirectToAction(nameof(Index));
            }
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("REPORT.RESOLVE")]
        public async Task<ActionResult> BlockJob(int jobId, string adminNote)
        {
            var (success, message) = await _trustSafetyService.BlockJobFromReportsAsync(jobId, GetAdminUserId(), adminNote);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(TargetDetail), new { type = "JOB", id = jobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("REPORT.BLACKLIST_COMPANY")]
        public async Task<ActionResult> BlockCompanyCascade(int companyId, string adminNote, bool addBlacklist = true, string returnType = "COMPANY", int returnId = 0)
        {
            var (success, message) = await _trustSafetyService.BlockCompanyCascadeAsync(companyId, GetAdminUserId(), adminNote, addBlacklist);
            TempData[success ? "Success" : "Error"] = message;
            if (returnId > 0)
                return RedirectToAction(nameof(TargetDetail), new { type = returnType, id = returnId });
            return RedirectToAction(nameof(TargetDetail), new { type = "COMPANY", id = companyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("REPORT.RESOLVE")]
        public async Task<ActionResult> Dismiss(string targetType, int targetId, string adminNote)
        {
            var (success, message) = await _trustSafetyService.DismissTargetReportsAsync(targetType, targetId, GetAdminUserId(), adminNote);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(TargetDetail), new { type = targetType, id = targetId });
        }

        [HttpGet]
        [RequirePermission("REPORT.SETTINGS_MANAGE")]
        public ActionResult Settings()
        {
            var dto = _trustSafetyService.GetSettings();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("REPORT.SETTINGS_MANAGE")]
        public ActionResult Settings(TrustSafetySettingDto dto)
        {
            var (success, message) = _trustSafetyService.UpdateSettings(dto, GetAdminUserId());
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Settings));
        }
    }
}
