using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.ViewModels;

namespace RMS.Web.Controllers
{
    /// <summary>
    /// Controller quản lý Job Alerts (Thông báo việc làm tự động).
    /// Xử lý UC-C05.
    /// </summary>
    [Authorize(Roles = "CANDIDATE,Candidate")]
    public class JobAlertController : Controller
    {
        private readonly IJobAlertService _jobAlertService;
        private readonly IUnitOfWork _unitOfWork;

        public JobAlertController(IJobAlertService jobAlertService, IUnitOfWork unitOfWork)
        {
            _jobAlertService = jobAlertService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>GET /JobAlert - Quản lý Thông báo Việc làm (Alert & Follow Company)</summary>
        [HttpGet]
        public async Task<ActionResult> Index(string tab = "alerts")
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var alerts = await _jobAlertService.GetAlertsForCandidateAsync(candidateId);
            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            int userId = candidate?.UserId ?? 0;

            var follows = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Where(f => f.CandidateId == candidateId)
                .OrderByDescending(f => f.FollowedAt)
                .ToList();
            var followedCompIds = follows.Select(f => f.CompanyId).Distinct().ToHashSet();
            var companiesMap = _unitOfWork.Companies.GetAll()
                .Where(c => followedCompIds.Contains(c.Id) && !c.IsDeleted)
                .ToDictionary(c => c.Id);
            var today = System.DateTime.Today;
            var jobCounts = _unitOfWork.Jobs.GetAll()
                .Where(j => followedCompIds.Contains(j.CompanyId) && !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= today)
                .GroupBy(j => j.CompanyId)
                .ToDictionary(g => g.Key, g => g.Count());

            var followedItems = follows
                .Where(f => companiesMap.ContainsKey(f.CompanyId))
                .Select(f => new FollowedCompanyNoticeItem
                {
                    CompanyId = f.CompanyId,
                    CompanyName = companiesMap[f.CompanyId].CompanyName,
                    LogoUrl = companiesMap[f.CompanyId].LogoUrl,
                    Address = companiesMap[f.CompanyId].Address,
                    ActiveJobCount = jobCounts.ContainsKey(f.CompanyId) ? jobCounts[f.CompanyId] : 0,
                    FollowedAt = f.FollowedAt
                }).ToList();

            var allNotifs = userId > 0
                ? _unitOfWork.Notifications.GetAll()
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(40)
                    .ToList()
                : new List<RMS.Core.Entities.Notification>();

            var followNotifs = allNotifs
                .Where(n => (n.Title ?? "").Contains("vừa đăng tin"))
                .Select(n => new NotificationFeedItem { Id = n.Id, Title = n.Title, Content = n.Content, IsRead = n.IsRead, CreatedAt = n.CreatedAt })
                .ToList();

            var alertNotifs = allNotifs
                .Where(n => (n.Title ?? "").Contains("Job Alert") || (n.Title ?? "").Contains("việc làm mới phù hợp"))
                .Select(n => new NotificationFeedItem { Id = n.Id, Title = n.Title, Content = n.Content, IsRead = n.IsRead, CreatedAt = n.CreatedAt })
                .ToList();

            var viewModel = new JobAlertIndexViewModel
            {
                Alerts = alerts,
                ActiveAlertCount = alerts.Count(a => a.IsActive),
                MaxAlerts = 5,
                ActiveTab = string.Equals(tab, "follow", System.StringComparison.OrdinalIgnoreCase) ? "follow" : "alerts",
                FollowedCompanies = followedItems,
                FollowNotifications = followNotifs,
                AlertNotifications = alertNotifs
            };

            return View(viewModel);
        }

        /// <summary>GET /JobAlert/Matches/{id} - Danh sách việc làm đang mở khớp với alert.</summary>
        [HttpGet]
        public async Task<ActionResult> Matches(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var alert = (await _jobAlertService.GetAlertsForCandidateAsync(candidateId))
                .FirstOrDefault(a => a.Id == id);
            if (alert == null) return HttpNotFound();

            var jobs = await _jobAlertService.GetMatchingJobsForAlertAsync(id, candidateId);
            return View(new JobAlertMatchesViewModel { Alert = alert, Jobs = jobs });
        }

        /// <summary>GET /JobAlert/Create - Form tạo Job Alert mới</summary>
        [HttpGet]
        public ActionResult Create()
        {
            var viewModel = new CreateJobAlertViewModel
            {
                Categories = GetCategorySelectItems(),
                SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList(),
                Locations = GetLocationSelectItems()
            };

            return View(viewModel);
        }

        /// <summary>POST /JobAlert/Create - Lưu Job Alert mới</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateJobAlertViewModel model)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                model.Categories = GetCategorySelectItems();
                model.SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList();
                model.Locations = GetLocationSelectItems();
                return View(model);
            }

            var dto = new CreateJobAlertDto
            {
                AlertName = model.AlertName,
                Keywords = model.Keywords,
                CategoryId = model.CategoryId,
                SubCategoryId = model.SubCategoryId,
                LocationId = model.LocationId,
                SalaryMin = model.SalaryMin,
                SalaryMax = model.SalaryMax,
                JobType = model.JobType
            };

            var result = await _jobAlertService.CreateAlertAsync(candidateId, dto);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                model.Categories = GetCategorySelectItems();
                model.SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList();
                model.Locations = GetLocationSelectItems();
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Index");
        }

        /// <summary>POST /JobAlert/Toggle/{id} - AJAX bật/tắt Job Alert</summary>
        [HttpPost]
        public async Task<ActionResult> Toggle(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _jobAlertService.ToggleAlertAsync(id, candidateId);
            return Json(new { success = result.Success, message = result.Message, isActive = result.Data }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>POST /JobAlert/Delete/{id} - AJAX xóa Job Alert</summary>
        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _jobAlertService.DeleteAlertAsync(id, candidateId);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
        }

        // Helpers
        private int GetCurrentCandidateId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId == 0) return 0;

            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
            return candidate?.Id ?? 0;
        }

        private List<CategorySelectItem> GetCategorySelectItems()
        {
            return _unitOfWork.Categories.GetAll()
                .Select(c => new CategorySelectItem { Id = c.Id, Name = c.Name })
                .OrderBy(c => c.Name)
                .ToList();
        }

        private List<LocationSelectItem> GetLocationSelectItems()
        {
            return _unitOfWork.Locations.GetAll()
                .Select(l => new LocationSelectItem { Id = l.Id, Name = l.Name })
                .OrderBy(l => l.Name)
                .ToList();
        }
    }
}
